using System.Globalization;

internal enum PieceKind
{
    Empty, Pawn, Lance, Knight, Silver, Gold, Bishop, Rook, King, Tokin, PromotedLance, PromotedKnight, PromotedSilver, Horse, Dragon
}

internal readonly record struct Piece(PieceKind Kind, bool Black)
{
    public bool Exists => Kind != PieceKind.Empty;
}

internal readonly record struct Move(int From, int To, PieceKind Drop = PieceKind.Empty, bool Promote = false)
{
    private static string Square(int index) => $"{9 - index % 9}{(char)('a' + index / 9)}";

    public string ToUsi() => Drop == PieceKind.Empty
        ? Square(From) + Square(To) + (Promote ? "+" : "")
        : $"{Position.Symbols[(int)Drop]}*{Square(To)}";
}

internal sealed partial class Position
{
    private const string StartSfen = "lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL";
    internal const string Symbols = " PLNSGBRK";
    private static readonly int[] PieceValues = [0, 100, 300, 320, 450, 550, 800, 1000, 0, 550, 550, 550, 550, 1000, 1200];
    private readonly Piece[] board;
    private readonly int[,] hands;
    private readonly bool black;

    private Position(Piece[] board, int[,] hands, bool black)
    {
        this.board = board;
        this.hands = hands;
        this.black = black;
    }

    public static Position Start() => ReadSfen(StartSfen, "b", "-");

    public static Position FromCommand(string[] words, bool trackRepetitions = false)
    {
        Position state;
        int cursor;
        if (words is ["startpos", ..])
        {
            state = Start();
            cursor = 1;
        }
        else if (words is ["sfen", var board, var turn, var hands, var moveNumber, ..] &&
                 int.TryParse(moveNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number >= 1)
        {
            state = ReadSfen(board, turn, hands);
            state.GamePly = number - 1;
            cursor = 5;
        }
        else
            throw new FormatException("Expected position startpos or position sfen.");

        var repetitionHistory = trackRepetitions ? new List<RepetitionEntry> { new(state.ResearchKey, null, false) } : null;
        if (cursor == words.Length)
        {
            state.repetitionHistory = repetitionHistory;
            return state;
        }
        if (words[cursor++] != "moves")
            throw new FormatException("Expected moves after the position.");
        for (; cursor < words.Length; cursor++)
        {
            var found = false;
            foreach (var move in state.LegalMoves())
            {
                if (move.ToUsi() != words[cursor])
                    continue;
                bool mover = state.black;
                state = state.Apply(move);
                if (repetitionHistory != null)
                    repetitionHistory.Add(new(state.ResearchKey, mover, state.ResearchInCheck));
                found = true;
                break;
            }
            if (!found)
                throw new FormatException($"Illegal move: {words[cursor]}");
        }
        state.repetitionHistory = repetitionHistory;
        return state;
    }

    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        var ranks = placement.Split('/');
        if (ranks.Length != 9 || turn is not ("b" or "w"))
            throw new FormatException("SFEN requires nine ranks and side b or w.");
        var board = new Piece[81];
        var hands = new int[2, 8];
        for (var rank = 0; rank < ranks.Length; rank++)
        {
            var file = 0;
            var promote = false;
            foreach (var symbol in ranks[rank])
            {
                if (!promote && symbol is >= '1' and <= '9')
                {
                    file += symbol - '0';
                    continue;
                }
                if (!promote && symbol == '+')
                {
                    promote = true;
                    continue;
                }
                var kind = ReadPiece(symbol);
                if (promote)
                    kind = Promoted(kind);
                if (kind == PieceKind.Empty || file >= 9)
                    throw new FormatException("Invalid SFEN rank.");
                board[rank * 9 + file++] = new(kind, char.IsUpper(symbol));
                promote = false;
            }
            if (file != 9 || promote)
                throw new FormatException("Invalid SFEN rank width.");
        }
        if (board.Count(p => p.Kind == PieceKind.King && p.Black) != 1 ||
            board.Count(p => p.Kind == PieceKind.King && !p.Black) != 1)
            throw new FormatException("SFEN requires one king per side.");
        if (inventory != "-")
        {
            var count = 0;
            foreach (var symbol in inventory)
            {
                if (symbol is >= '0' and <= '9')
                {
                    count = count * 10 + symbol - '0';
                    if (count is < 1 or > 18)
                        throw new FormatException("Invalid SFEN hand count.");
                    continue;
                }
                var kind = ReadPiece(symbol);
                if (kind is PieceKind.Empty or PieceKind.King)
                    throw new FormatException("Invalid piece in hand.");
                ref var quantity = ref hands[Side(char.IsUpper(symbol)), (int)kind];
                if (quantity != 0)
                    throw new FormatException("Duplicate SFEN hand piece.");
                quantity = Math.Max(1, count);
                count = 0;
            }
            if (count != 0)
                throw new FormatException("SFEN hand count needs a piece.");
        }
        return new(board, hands, turn == "b");
    }

    public bool BlackToMove => black;
    public static AvoidPolicy? Policy
    {
        get; set;
    }
    public IEnumerable<Move> AllLegalMoves() => LegalMoves();
    public Position After(Move move) => Apply(move);
    internal int ResearchEvaluation => Material(black);
    internal bool ResearchInCheck => InCheck(black);
    // 子局面を評価せず、手の捕獲・成り情報だけで順序を決める。
    internal int ResearchOrderScore(Move move) => PieceValues[(int)board[move.To].Kind] * 2 +
        (move.Promote ? PieceValues[(int)Promoted(board[move.From].Kind)] - PieceValues[(int)board[move.From].Kind] : 0);
    internal string ResearchKey => (black ? "b:" : "w:") +
        string.Join(',', board.Select(p => (p.Black ? 1 : -1) * (int)p.Kind)) + ":" +
        string.Join(',', hands.Cast<int>());
    public string[] PolicyFeatures(Move move)
    {
        int Orient(int square) => black ? square : 80 - square;
        var piece = move.Drop != PieceKind.Empty ? move.Drop : board[move.From].Kind;
        return ["piece:"+piece, "to:"+piece+":"+Orient(move.To),
            "from:"+piece+":"+(move.From < 0 ? -1 : Orient(move.From)),
            "capture:"+board[move.To].Kind, "promote:"+move.Promote,
            "drop:"+(move.Drop != PieceKind.Empty), "check:"+Apply(move).InCheck(!black)];
    }
    public int LastScore
    {
        get; private set;
    }
    public long LastNodes
    {
        get; private set;
    }
    [ThreadStatic] private static long? searchDeadline;
    public int LastDepth
    {
        get; private set;
    }
    public bool LastTimedOut
    {
        get; private set;
    }
    private static void CheckSearchTime()
    {
        if (searchDeadline is long d && System.Diagnostics.Stopwatch.GetTimestamp() >= d)
            throw new TimeoutException("research search budget");
    }
    // 試作。USIで渡された履歴だけを対象に、王手を続けた側が４回目で負ける着手を外す。
    private sealed record RepetitionEntry(string Key, bool? MoverBlack, bool Check);
    private List<RepetitionEntry>? repetitionHistory;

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

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    internal static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key,
        string? attackKey = null, string? replyKey = null) =>
        history.GetValueOrDefault(key) + (key == attackKey ? 1 : 0) + (key == replyKey ? 1 : 0) < 3;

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
    private IEnumerable<Move> LegalMoves(bool allowDrops = true)
    {
        CheckSearchTime();
        for (var from = 0; from < board.Length; from++)
        {
            var piece = board[from];
            if (!piece.Exists || piece.Black != black)
                continue;
            for (var to = 0; to < board.Length; to++)
            {
                CheckSearchTime();
                var target = board[to];
                if ((target.Exists && target.Black == black) || target.Kind == PieceKind.King || !CanReach(piece, from, to))
                    continue;
                var distance = FarRank(to);
                if (!DeadRank(piece.Kind, distance))
                {
                    var ordinary = new Move(from, to);
                    if (!Apply(ordinary).InCheck(black))
                        yield return ordinary;
                }
                if (Promoted(piece.Kind) != PieceKind.Empty && (FarRank(from) < 3 || distance < 3))
                {
                    var promotion = new Move(from, to, Promote: true);
                    if (!Apply(promotion).InCheck(black))
                        yield return promotion;
                }
            }
        }
        if (!allowDrops)
            yield break;
        for (var kind = PieceKind.Pawn; kind <= PieceKind.Rook; kind++)
        {
            if (hands[Side(black), (int)kind] == 0)
                continue;
            for (var to = 0; to < board.Length; to++)
            {
                CheckSearchTime();
                if (board[to].Exists || DeadRank(kind, FarRank(to)) || kind == PieceKind.Pawn && PawnInFile(to % 9))
                    continue;
                var drop = new Move(-1, to, kind);
                var next = Apply(drop);
                if (next.InCheck(black))
                    continue;
                // An adjacent pawn check cannot be blocked by a defensive drop.
                var ahead = to + (black ? -9 : 9);
                if (kind == PieceKind.Pawn && next.board[ahead] == new Piece(PieceKind.King, !black) &&
                    !next.LegalMoves(allowDrops: false).Any())
                    continue;
                yield return drop;
            }
        }
    }

    private bool PawnInFile(int file)
    {
        for (var i = file; i < board.Length; i += 9)
            if (board[i] == new Piece(PieceKind.Pawn, black))
                return true;
        return false;
    }

    private Position Apply(Move move)
    {
        var nextBoard = (Piece[])board.Clone();
        var nextHands = (int[,])hands.Clone();
        if (move.Drop != PieceKind.Empty)
        {
            nextHands[Side(black), (int)move.Drop]--;
            nextBoard[move.To] = new(move.Drop, black);
        }
        else
        {
            var target = board[move.To];
            if (target.Exists)
                nextHands[Side(black), (int)Unpromoted(target.Kind)]++;
            var piece = board[move.From];
            nextBoard[move.To] = move.Promote ? piece with
            {
                Kind = Promoted(piece.Kind)
            } : piece;
            nextBoard[move.From] = default;
        }
        return new(nextBoard, nextHands, !black)
        {
            GamePly = GamePly + 1
        };
    }

    private bool InCheck(bool side)
    {
        var king = Array.IndexOf(board, new Piece(PieceKind.King, side));
        for (var source = 0; source < board.Length; source++)
            if (board[source] is { Exists: true } piece && piece.Black != side && CanReach(piece, source, king))
                return true;
        return false;
    }

    private bool CanReach(Piece piece, int from, int to)
    {
        if (from == to)
            return false;
        var dx = to % 9 - from % 9;
        var dy = to / 9 - from / 9;
        var forward = piece.Black ? -dy : dy;
        var x = Math.Abs(dx);
        var y = Math.Abs(dy);
        var kingStep = x <= 1 && y <= 1;
        var diagonal = x == y;
        var straight = x == 0 || y == 0;
        return piece.Kind switch
        {
            PieceKind.Pawn => x == 0 && forward == 1,
            PieceKind.Lance => x == 0 && forward > 0 && PathClear(from, to, dx, dy),
            PieceKind.Knight => x == 1 && forward == 2,
            PieceKind.Silver => x <= 1 && (forward == 1 || forward == -1 && x == 1),
            PieceKind.Gold or PieceKind.Tokin or PieceKind.PromotedLance or PieceKind.PromotedKnight or PieceKind.PromotedSilver
                => kingStep && (forward != -1 || x == 0),
            PieceKind.Bishop => diagonal && PathClear(from, to, dx, dy),
            PieceKind.Rook => straight && PathClear(from, to, dx, dy),
            PieceKind.King => kingStep,
            PieceKind.Horse => kingStep || diagonal && PathClear(from, to, dx, dy),
            PieceKind.Dragon => kingStep || straight && PathClear(from, to, dx, dy),
            _ => false,
        };
    }

    private bool PathClear(int from, int to, int dx, int dy)
    {
        var step = Math.Sign(dx) + 9 * Math.Sign(dy);
        for (var square = from + step; square != to; square += step)
            if (board[square].Exists)
                return false;
        return true;
    }

    private int Material(bool own)
    {
        var score = 0;
        foreach (var piece in board)
            score += PieceValues[(int)piece.Kind] * (piece.Black == own ? 1 : -1);
        for (var kind = PieceKind.Pawn; kind <= PieceKind.Rook; kind++)
            score += (hands[Side(own), (int)kind] - hands[Side(!own), (int)kind]) * PieceValues[(int)kind];
        return score;
    }

    private int FarRank(int square) => black ? square / 9 : 8 - square / 9;
    private static int Side(bool black) => black ? 0 : 1;
    private static bool DeadRank(PieceKind kind, int distance) =>
        kind == PieceKind.Knight ? distance < 2 : distance == 0 && kind is PieceKind.Pawn or PieceKind.Lance;
    private static PieceKind ReadPiece(char symbol) => (PieceKind)Math.Max(0, Symbols.IndexOf(char.ToUpperInvariant(symbol)));
    private static PieceKind Promoted(PieceKind kind) => kind switch
    {
        PieceKind.Pawn => PieceKind.Tokin,
        PieceKind.Lance => PieceKind.PromotedLance,
        PieceKind.Knight => PieceKind.PromotedKnight,
        PieceKind.Silver => PieceKind.PromotedSilver,
        PieceKind.Bishop => PieceKind.Horse,
        PieceKind.Rook => PieceKind.Dragon,
        _ => PieceKind.Empty,
    };
    private static PieceKind Unpromoted(PieceKind kind) => kind switch
    {
        PieceKind.Tokin => PieceKind.Pawn,
        PieceKind.PromotedLance => PieceKind.Lance,
        PieceKind.PromotedKnight => PieceKind.Knight,
        PieceKind.PromotedSilver => PieceKind.Silver,
        PieceKind.Horse => PieceKind.Bishop,
        PieceKind.Dragon => PieceKind.Rook,
        _ => kind,
    };
}
