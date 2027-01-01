// NODE[15]: 駒得評価を先読みで拡張する
internal sealed partial class Position
{
    public int LastScore
    {
        get; private set;
    }
    public long LastNodes
    {
        get; private set;
    }
    public int LastDepth
    {
        get; private set;
    }
    public bool LastTimedOut
    {
        get; private set;
    }
    internal IReadOnlySet<Move> PerpetualCheckLossMoves()
    {
        if (repetitionHistory == null)
            return new HashSet<Move>();
        // 自分が最後に王手を掛けなかった手の直後から、同一局面が３回必要。
        var start = repetitionHistory.FindLastIndex(entry => entry.MoverBlack == black && !entry.Check);
        var repeated = repetitionHistory.Skip(Math.Max(0, start))
            .GroupBy(entry => entry.Key).Where(group => group.Count() >= 3)
            .Select(group => group.Key).ToHashSet();
        if (repeated.Count == 0)
            return new HashSet<Move>();

        bool WouldLose(Position state)
        {
            CheckSearchTime();
            return repeated.Contains(state.ResearchKey);
        }

        var rejected = new HashSet<Move>();
        foreach (var move in LegalMoves())
        {
            var next = Apply(move);
            if (!next.InCheck(!black))
                continue;
            if (WouldLose(next) || next.LegalMoves().Any(reply => WouldLose(next.Apply(reply))))
                rejected.Add(move);
        }
        return rejected;
    }

    internal IEnumerable<Move> RootMoves(bool avoidPerpetualCheckLoss)
    {
        if (!avoidPerpetualCheckLoss)
            return LegalMoves();
        var rejected = PerpetualCheckLossMoves();
        if (rejected.Count == 0)
            return LegalMoves();
        var alternatives = LegalMoves().Where(move => !rejected.Contains(move)).ToArray();
        return alternatives.Length > 0 ? alternatives : LegalMoves();
    }

    public Move? BestMove(int milliseconds = 200, bool immediateMateFirstPass = false, bool avoidImmediateMateOnTimeout = false, bool avoidPerpetualCheckLoss = false, bool scoreQuietFourfoldRepetition = false, bool reviewBishopExchange = false, bool checkForcedMateInThree = false, bool checkTwoReplyMateInThree = false, BeginnerMoveOptions beginner = default, bool checkThreeReplyMateInThree = false, bool checkMateInThreeWithHistory = false, bool checkFourReplyMateInThree = false, bool scoreNonPerpetualFourfoldRepetition = false)
    {
        if (milliseconds < 0 || milliseconds > 1000)
            throw new ArgumentOutOfRangeException(nameof(milliseconds));
        LastNodes = 0;
        LastScore = 0;
        LastDepth = 0;
        LastTimedOut = false;
        // 時間切れでも未検証手やresignへ置換せず、最初の合法手を保持する。
        var budgetStart = System.Diagnostics.Stopwatch.GetTimestamp();
        Move[]? checkedRoots = null;
        var previousDeadline = searchDeadline;
        if (avoidPerpetualCheckLoss && repetitionHistory != null && milliseconds >= 4)
        {
            // 王手千日手の検査も持ち時間の一部。読み切れなければ旧方針で着手する。
            searchDeadline = budgetStart + (long)(Math.Min(25, milliseconds / 4.0)
                / 1000.0 * System.Diagnostics.Stopwatch.Frequency);
            try
            {
                var rejected = PerpetualCheckLossMoves();
                if (rejected.Count > 0)
                {
                    var alternatives = LegalMoves().Where(move => !rejected.Contains(move)).ToArray();
                    if (alternatives.Length > 0)
                        checkedRoots = alternatives;
                }
            }
            catch (TimeoutException) { }
            finally { searchDeadline = previousDeadline; }
        }
        if (beginner.Enabled && milliseconds >= 4)
        {
            searchDeadline = budgetStart + (long)(milliseconds / 4.0 / 1000 * System.Diagnostics.Stopwatch.Frequency);
            try
            {
                checkedRoots = PracticeCandidates(checkedRoots ?? LegalMoves().ToArray(), beginner, immediateMateFirstPass);
            }
            catch (TimeoutException) { }
            finally { searchDeadline = previousDeadline; }
        }
        Move? best = (checkedRoots ?? LegalMoves()).Select(m => (Move?)m).FirstOrDefault();
        if (best is null)
            return null;
        LastScore = Apply(best.Value).Material(black);
        var quietRepeated = scoreQuietFourfoldRepetition && repetitionHistory != null
            ? repetitionHistory.Skip(repetitionHistory.FindLastIndex(entry => entry.Check) + 1)
                .GroupBy(entry => entry.Key).Where(group => group.Count() >= 3)
                .Select(group => group.Key).ToHashSet()
            : null;
        // 初回の同一局面から両陣営に非王手があれば、連続王手ではない千日手を判定できる。
        var mixedRepeated = scoreNonPerpetualFourfoldRepetition && repetitionHistory != null
            ? repetitionHistory.Select((entry, index) => (entry.Key, index))
                .GroupBy(entry => entry.Key).Where(group => group.Count() >= 3)
                .ToDictionary(group => group.Key, group =>
                {
                    int first = group.TakeLast(3).First().index;
                    var interval = repetitionHistory.Skip(first + 1);
                    return (BlackQuiet: interval.Any(entry => entry.MoverBlack == true && !entry.Check),
                        WhiteQuiet: interval.Any(entry => entry.MoverBlack == false && !entry.Check));
                })
            : null;
        bool OrdinaryDraw(Position next, Position? previous = null)
        {
            if (mixedRepeated != null && mixedRepeated.TryGetValue(next.ResearchKey, out var quiet))
            {
                if (previous != null && !previous.ResearchInCheck)
                {
                    if (black)
                        quiet.BlackQuiet = true;
                    else
                        quiet.WhiteQuiet = true;
                }
                if (!next.ResearchInCheck)
                {
                    bool mover = previous == null ? black : !black;
                    if (mover)
                        quiet.BlackQuiet = true;
                    else
                        quiet.WhiteQuiet = true;
                }
                if (quiet.BlackQuiet && quiet.WhiteQuiet)
                    return true;
            }
            return quietRepeated is { Count: > 0 } && quietRepeated.Contains(next.ResearchKey)
                && (previous == null || !previous.ResearchInCheck);
        }
        var drawMoves = quietRepeated is { Count: > 0 } || mixedRepeated is { Count: > 0 } ? new HashSet<Move>() : null;
        Move? deeper = null;
        int score2 = int.MinValue;
        bool fallbackAllowsMate = false;
        var forcedReplies = checkForcedMateInThree ? new List<(Move Attack, Position FirstReply, Position? SecondReply, Position? ThirdReply, Position? FourthReply)>() : null;
        var prior = searchDeadline;
        searchDeadline = (avoidPerpetualCheckLoss || scoreQuietFourfoldRepetition || scoreNonPerpetualFourfoldRepetition || beginner.Enabled ? budgetStart : System.Diagnostics.Stopwatch.GetTimestamp()) + (long)(milliseconds / 1000.0 * System.Diagnostics.Stopwatch.Frequency);
        try
        {
            var roots = new List<Move>();
            int score1 = int.MinValue;
            foreach (var move in checkedRoots ?? LegalMoves())
            {
                CheckSearchTime();
                roots.Add(move);
                LastNodes++;
                var next = Apply(move);
                bool checksKing = next.InCheck(!black);
                if (OrdinaryDraw(next))
                {
                    drawMoves!.Add(move);
                    if (0 > score1)
                    {
                        score1 = 0;
                        best = move;
                        LastScore = 0;
                    }
                    continue;
                }
                if (immediateMateFirstPass && checksKing && !next.LegalMoves().Any())
                {
                    LastScore = 100000;
                    LastDepth = 1;
                    return move;
                }
                int score = next.Material(black) + (checksKing ? 20 : 0);
                if (score > score1)
                {
                    score1 = score;
                    best = move;
                    LastScore = score;
                }
            }
            LastDepth = 1;
            var penalties = Policy?.Penalties(this, roots) ?? new Dictionary<Move, int>();
            if (penalties.Count > 0)
            {
                int ShallowScore(Move move) => drawMoves?.Contains(move) == true ? 0
                    : Apply(move).Material(black) + (Apply(move).InCheck(!black) ? 20 : 0) + penalties[move];
                best = roots.OrderByDescending(ShallowScore).First();
                LastScore = ShallowScore(best.Value);
            }
            deeper = best;
            foreach (var move in roots)
            {
                CheckSearchTime();
                if (drawMoves?.Contains(move) == true)
                {
                    if (0 > score2)
                    {
                        score2 = 0;
                        deeper = move;
                    }
                    continue;
                }
                var next = Apply(move);
                int worst = int.MaxValue;
                bool any = false, worstIsDraw = false;
                bool checkCandidate = forcedReplies != null && next.InCheck(!black);
                int replyCount = 0;
                Position? firstReply = null;
                Position? secondReply = null;
                Position? thirdReply = null;
                Position? fourthReply = null;
                bool canReplyDraw = drawMoves != null;
                foreach (var reply in next.LegalMoves())
                {
                    CheckSearchTime();
                    any = true;
                    LastNodes++;
                    var after = next.Apply(reply);
                    if (checkCandidate)
                    {
                        replyCount++;
                        if (replyCount == 1)
                        {
                            firstReply = after;
                        }
                        else if (replyCount == 2 && (checkTwoReplyMateInThree || checkThreeReplyMateInThree || checkFourReplyMateInThree))
                        {
                            secondReply = after;
                        }
                        else if (replyCount == 3 && (checkThreeReplyMateInThree || checkFourReplyMateInThree))
                        {
                            thirdReply = after;
                        }
                        else if (replyCount == 4 && checkFourReplyMateInThree)
                        {
                            fourthReply = after;
                        }
                        else
                        {
                            firstReply = null;
                            secondReply = null;
                            thirdReply = null;
                            fourthReply = null;
                        }
                    }
                    // 詰みを通常の駒損へ丸めない。相手の応手後は自分の手番。
                    bool replyDraw = canReplyDraw && OrdinaryDraw(after, next);
                    int value = replyDraw ? 0 : after.InCheck(black) && !after.LegalMoves().Any()
                        ? -100000 : after.Material(black) + (after.InCheck(!black) ? 20 : 0);
                    if (value < worst)
                    {
                        worst = value;
                        worstIsDraw = replyDraw;
                    }
                    else if (value == worst && replyDraw)
                        worstIsDraw = true;
                }
                if (!any)
                    worst = next.InCheck(!black) ? 100000 : next.Material(black);
                if (firstReply != null && (replyCount == 1 || (replyCount == 2 && checkTwoReplyMateInThree && secondReply != null) || (replyCount == 3 && checkThreeReplyMateInThree && thirdReply != null) || (replyCount == 4 && fourthReply != null)))
                    forcedReplies!.Add((move, firstReply, secondReply, thirdReply, fourthReply));
                // 学習値は候補の減点。詰みの証明は学習値より優先する。
                if (!worstIsDraw && Math.Abs(worst) < 90000)
                    worst += penalties.GetValueOrDefault(move);
                if (avoidImmediateMateOnTimeout && move == best && worst == -100000)
                    fallbackAllowsMate = true;
                if (worst > score2)
                {
                    score2 = worst;
                    deeper = move;
                }
            }
            // 途中の候補と全候補を比較しない。二手読み全体の完了時だけ採用する。
            CheckSearchTime();
            best = deeper;
            LastScore = score2;
            LastDepth = 2;
            // 王手への合法応手が一つ、または追加オプションで二つ・三つある場合、
            // すべての応手に対して次の一手で詰むことを確認する。
            var mateHistory = checkMateInThreeWithHistory && forcedReplies is { Count: > 0 } && score2 < 90000 && repetitionHistory != null
                ? repetitionHistory.GroupBy(entry => entry.Key).ToDictionary(group => group.Key, group => group.Count())
                : null;
            bool mayProveMate = forcedReplies != null && score2 < 90000 && (mateHistory != null
                ? !mateHistory.Values.Any(count => count >= 4)
                : drawMoves is null && (repetitionHistory is null || repetitionHistory.Select(entry => entry.Key).Distinct().Count() == repetitionHistory.Count));
            if (forcedReplies != null && mayProveMate)
            {
                foreach (var (attack, firstReply, secondReply, thirdReply, fourthReply) in forcedReplies)
                {
                    CheckSearchTime();
                    // 千日手と連続王手による終局をまたいで詰みを証明しない。
                    string? attackKey = mateHistory != null ? Apply(attack).ResearchKey : null;
                    if (attackKey != null && !IsBeforeFourfold(mateHistory!, attackKey))
                        continue;
                    if (!HasImmediateMate(firstReply, attackKey)
                        || (secondReply != null && !HasImmediateMate(secondReply, attackKey))
                        || (thirdReply != null && !HasImmediateMate(thirdReply, attackKey))
                        || (fourthReply != null && !HasImmediateMate(fourthReply, attackKey)))
                        continue;
                    LastScore = 99997;
                    LastDepth = 3;
                    return attack;
                }
            }

            bool HasImmediateMate(Position reply, string? attackKey)
            {
                string? replyKey = attackKey != null ? reply.ResearchKey : null;
                if (replyKey != null && !IsBeforeFourfold(mateHistory!, replyKey, attackKey))
                    return false;
                foreach (Move nextAttack in reply.LegalMoves())
                {
                    CheckSearchTime();
                    Position defended = reply.Apply(nextAttack);
                    LastNodes++;
                    if (defended.InCheck(defended.black) && !defended.LegalMoves().Any()
                        && (mateHistory == null || IsBeforeFourfold(mateHistory, defended.ResearchKey, attackKey, replyKey)))
                        return true;
                }
                return false;
            }

            // 角交換を可能にする歩の候補は、直後の駒損だけでなく取り返しまで比べる。
            if (reviewBishopExchange && best is Move baseline && score2 > -90000
                && score2 <= Material(black) - 100 && penalties.Count == 0 && drawMoves is null
                && !InCheck(black)
                && ReviewBishopExchange(baseline, roots) is { } exchange)
            {
                best = exchange.Move;
                LastScore = exchange.Score;
                LastDepth = 4;
            }
        }
        catch (TimeoutException)
        {
            LastTimedOut = true;
            // 元の退避手で詰みが確認できた場合だけ、全応手を読み終えた候補へ替える。
            if (fallbackAllowsMate && deeper is Move alternative && score2 > -90000)
            {
                best = alternative;
                LastScore = score2;
            }
        }
        finally { searchDeadline = prior; }
        return best;
    }

    private (Move Move, int Score)? ReviewBishopExchange(Move baseline, List<Move> roots)
    {
        // 通常候補が相手の角道に盤上の歩を直接差し出す場合だけ比較する。
        if (baseline.Drop != PieceKind.Empty || board[baseline.From].Kind != PieceKind.Pawn)
            return null;

        var baselinePosition = Apply(baseline);
        if (baselinePosition.board[baseline.To].Kind != PieceKind.Pawn)
            return null;

        bool pawnExposed = false;
        foreach (var reply in baselinePosition.LegalMoves())
        {
            CheckSearchTime();
            if (reply.Drop == PieceKind.Empty && reply.To == baseline.To
                && baselinePosition.board[reply.From].Kind == PieceKind.Bishop)
            {
                pawnExposed = true;
                break;
            }
        }
        if (!pawnExposed)
            return null;
        var exchanges = new List<Move>();
        foreach (var move in roots)
        {
            CheckSearchTime();
            if (move == baseline || move.Drop != PieceKind.Empty || board[move.From].Kind != PieceKind.Pawn)
                continue;
            var next = Apply(move);
            foreach (var reply in next.LegalMoves())
            {
                CheckSearchTime();
                if (reply.Drop != PieceKind.Empty || next.board[reply.From].Kind != PieceKind.Bishop
                    || next.board[reply.To].Kind != PieceKind.Bishop)
                    continue;
                var after = next.Apply(reply);
                if (!after.LegalMoves().Any(recapture => recapture.To == reply.To))
                    continue;
                exchanges.Add(move);
                break;
            }
        }
        if (exchanges.Count == 0)
            return null;

        int Search(Position position, int depth, int alpha, int beta)
        {
            CheckSearchTime();
            LastNodes++;
            if (depth == 0)
                return position.InCheck(position.black) && !position.LegalMoves().Any()
                    ? -100000 : position.Material(position.black);
            var legal = position.LegalMoves().OrderByDescending(position.ResearchOrderScore).ToArray();
            if (legal.Length == 0)
                return position.InCheck(position.black) ? -100000 : position.Material(position.black);
            int best = -100001;
            foreach (var move in legal)
            {
                int score = -Search(position.Apply(move), depth - 1, -beta, -alpha);
                best = Math.Max(best, score);
                alpha = Math.Max(alpha, score);
                if (alpha >= beta)
                    break;
            }
            return best;
        }

        int baselineScore = -Search(Apply(baseline), 3, -100001, 100001);
        int bestScore = baselineScore;
        Move? bestMove = null;
        foreach (var exchange in exchanges)
        {
            int score = -Search(Apply(exchange), 3, -100001, 100001);
            if (score <= bestScore)
                continue;
            bestScore = score;
            bestMove = exchange;
        }
        CheckSearchTime();
        return bestMove is Move chosen ? (chosen, bestScore) : null;
    }
}
