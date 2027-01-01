// NODE[6]: 駒の移動・局面更新・王手と合法手
internal sealed partial class Position
{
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
