// NODE[14]: 既存の合法手を作戦で絞る
internal enum CapturePreference
{
    Off, Any, AvoidLosingExchange
}

internal readonly record struct BeginnerMoveOptions(bool KeepCornerLances, bool AdvanceCentralPawns, bool AvoidImmediateCapture, CapturePreference PreferCaptures = CapturePreference.Off, bool PreferPromotions = false, bool PreferProtectedPawnExchange = false)
{
    internal bool Enabled => KeepCornerLances || AdvanceCentralPawns || AvoidImmediateCapture || PreferCaptures != CapturePreference.Off || PreferPromotions;
    internal static BeginnerMoveOptions All => new(true, true, true, CapturePreference.AvoidLosingExchange, true);
}

internal sealed partial class Position
{
    internal bool IsImmediateMate(Move move)
    {
        CheckSearchTime();
        var after = Apply(move);
        return after.InCheck(after.black) && !after.LegalMoves().Any();
    }

    internal Move[] PracticeCandidates(Move[] legal, BeginnerMoveOptions options, bool immediateMateFirstPass)
    {
        if (immediateMateFirstPass)
        {
            var mates = legal.Where(IsImmediateMate).ToArray();
            if (mates.Length != 0)
                return mates;
        }
        return BeginnerCandidates(legal, options);
    }

    // Each strategy is optional. Never remove the last legal move.
    internal Move[] BeginnerCandidates(Move[] legal, BeginnerMoveOptions options)
    {
        if (!options.Enabled || legal.Length == 0)
            return legal;
        var candidates = options.PreferPromotions ? FilterPromotionChoices(legal) : legal;
        if (options.PreferCaptures == CapturePreference.AvoidLosingExchange)
            candidates = Prefer(candidates, move => !IsLosingCapture(move));

        var exchangeMoves = options.PreferProtectedPawnExchange && options.AvoidImmediateCapture && !InCheck(black)
            ? candidates.Where(IsProtectedPawnExchange).ToHashSet() : null;
        if (exchangeMoves is { Count: > 0 })
        {
            var exposed = exchangeMoves.Where(AllowsImmediateMajorCapture).ToArray();
            if (exposed.Length > 0 && candidates.Any(move => !exchangeMoves.Contains(move)
                && !AllowsImmediateMajorCapture(move)
                && (board[move.To].Exists || !Apply(move).CanCaptureImmediately(move.To))))
            {
                foreach (var move in exposed)
                    exchangeMoves.Remove(move);
            }
        }
        if (options.AvoidImmediateCapture)
            candidates = Prefer(candidates, move => board[move.To].Exists || exchangeMoves?.Contains(move) == true || !Apply(move).CanCaptureImmediately(move.To));

        if (options.PreferCaptures != CapturePreference.Off)
            candidates = Prefer(candidates, move => board[move.To].Exists);

        if (InCheck(black))
            return candidates;
        if (exchangeMoves is { Count: > 0 } && !candidates.Any(move => board[move.To].Exists))
            candidates = Prefer(candidates, exchangeMoves.Contains);

        if (options.KeepCornerLances)
            candidates = Prefer(candidates, move => !IsQuietCornerLanceMove(move));

        if (options.AdvanceCentralPawns && GamePly < 8 && CentralPawnsAdvanced() < 2
            && !candidates.Any(move => board[move.To].Exists))
            candidates = Prefer(candidates, IsInitialCentralPawnPush);

        return candidates;
    }

    // 歩交換により大駒を取られる場合は、他の安全な着手を候補に残す。
    private bool AllowsImmediateMajorCapture(Move move)
    {
        var after = Apply(move);
        for (int square = 0; square < board.Length; square++)
        {
            CheckSearchTime();
            var piece = after.board[square];
            if (piece.Black == black
                && piece.Kind is PieceKind.Rook or PieceKind.Bishop or PieceKind.Dragon or PieceKind.Horse
                && after.CanCaptureImmediately(square))
                return true;
        }
        return false;
    }

    // 歩を突いた先で相手の歩が取ってきても、安全に取り返せる場合だけ歩交換を許す。
    private bool IsProtectedPawnExchange(Move move)
    {
        if (move.Drop != PieceKind.Empty || move.Promote || board[move.From].Kind != PieceKind.Pawn || board[move.To].Exists)
            return false;
        var after = Apply(move);
        var captures = after.LegalMoves().Where(reply => reply.To == move.To).ToArray();
        if (captures.Length == 0)
            return false;
        foreach (var capture in captures)
        {
            CheckSearchTime();
            if (after.board[capture.From].Kind != PieceKind.Pawn || capture.Promote)
                return false;
            var reply = after.Apply(capture);
            if (!reply.LegalMoves().Any(recapture => recapture.To == move.To && !reply.Apply(recapture).CanCaptureImmediately(move.To)))
                return false;
        }
        return true;
    }

    /// <summary>高い駒で、安い駒を取った後、取り返されるかを調べます。</summary>
    /// <param name="move">現在の手番側の任意の合法手</param>
    /// <returns>高い駒で、安い駒を取った後、取り返される場合は true。それ以外は false。</returns>
    /// <remarks>
    ///     <pre>
    ///         例：飛車で歩を取り、その飛車を相手が直後に取れる場合は true。
    ///         さらに先の取り合いや、駒を捨てて詰ます利益までは判定しません。
    ///         副作用：元の盤面を変更せず、標準出力にも書きません。
    ///         内部で探索時間を確認するため、制限時間に達すると例外が伝わります。
    ///     </pre>
    /// </remarks>
    private bool IsLosingCapture(Move move)
    {
        // 移動先に駒がなければ、駒を取る手ではないです。
        if (!board[move.To].Exists) return false;

        // 取る駒より、自分の駒が安い場合は、駒損にならないです。
        if (ExchangePieceRank(board[move.From].Kind) <= ExchangePieceRank(board[move.To].Kind)) return false;

        // 高い駒で、安い駒を取ろうとしているか。
        return Apply(move).CanCaptureImmediately(move.To);
    }

    private static int ExchangePieceRank(PieceKind kind) => kind switch
    {
        PieceKind.King => 14,
        PieceKind.Dragon => 13,
        PieceKind.Horse => 12,
        PieceKind.Rook => 11,
        PieceKind.Bishop => 10,
        PieceKind.Gold => 9,
        PieceKind.PromotedSilver => 8,
        PieceKind.Silver => 7,
        PieceKind.PromotedKnight => 6,
        PieceKind.PromotedLance => 5,
        PieceKind.Knight => 4,
        PieceKind.Lance => 3,
        PieceKind.Tokin => 2,
        PieceKind.Pawn => 1,
        _ => 0,
    };

    // Compare the two variants of the same move without preferring a different destination.
    private Move[] FilterPromotionChoices(Move[] legal)
    {
        var available = legal.ToHashSet();
        return legal.Where(move =>
        {
            CheckSearchTime();
            if (move.Drop != PieceKind.Empty || !available.Contains(move with
            {
                Promote = !move.Promote
            }))
                return true;

            var preferred = board[move.From].Kind switch
            {
                PieceKind.Pawn or PieceKind.Bishop or PieceKind.Rook => (bool?)true,
                PieceKind.Lance when FarRank(move.To) == 1 => true,
                PieceKind.Knight => !KnightHasUsefulUnpromotedAttack(move),
                _ => null,
            };
            return preferred == null || move.Promote == preferred.Value;
        }).ToArray();
    }

    // Preserve a knight's jump when it attacks an enemy piece or covers a square next to the enemy king.
    private bool KnightHasUsefulUnpromotedAttack(Move move)
    {
        var after = Apply(move with
        {
            Promote = false
        });
        var knight = after.board[move.To];
        var king = Array.IndexOf(after.board, new Piece(PieceKind.King, !black));
        for (int target = 0; target < after.board.Length; target++)
        {
            if (!after.CanReach(knight, move.To, target))
                continue;
            var piece = after.board[target];
            if (piece.Exists && piece.Black != black)
                return true;
            if (Math.Abs(target / 9 - king / 9) <= 1 && Math.Abs(target % 9 - king % 9) <= 1)
                return true;
        }
        return false;
    }

    private static Move[] Prefer(Move[] candidates, Func<Move, bool> predicate)
    {
        var preferred = new List<Move>();
        foreach (var move in candidates)
        {
            CheckSearchTime();
            if (predicate(move))
                preferred.Add(move);
        }
        return preferred.Count == 0 ? candidates : preferred.ToArray();
    }

    private bool IsQuietCornerLanceMove(Move move)
    {
        int home = black ? 72 : 0;
        return move.Drop == PieceKind.Empty && (move.From == home || move.From == home + 8)
            && board[move.From].Kind == PieceKind.Lance && !board[move.To].Exists;
    }

    private int CentralPawnsAdvanced()
    {
        int home = black ? 54 : 18;
        return Enumerable.Range(1, 7).Count(file => board[home + file] != new Piece(PieceKind.Pawn, black));
    }

    private bool IsInitialCentralPawnPush(Move move)
    {
        int home = black ? 54 : 18;
        return move.Drop == PieceKind.Empty && move.From > home && move.From < home + 8
            && board[move.From].Kind == PieceKind.Pawn && !board[move.To].Exists;
    }

    // Test only legal captures of the destination, including moves that must promote.
    private bool CanCaptureImmediately(int target)
    {
        if (!board[target].Exists || board[target].Black == black || board[target].Kind == PieceKind.King)
            return false;
        for (int from = 0; from < board.Length; from++)
        {
            CheckSearchTime();
            var piece = board[from];
            if (!piece.Exists || piece.Black != black || !CanReach(piece, from, target))
                continue;
            bool promote = DeadRank(piece.Kind, FarRank(target));
            if (promote && (Promoted(piece.Kind) == PieceKind.Empty || (FarRank(from) >= 3 && FarRank(target) >= 3)))
                continue;
            if (!Apply(new Move(from, target, Promote: promote)).InCheck(black))
                return true;
        }
        return false;
    }
}
