using System.Globalization;

// NODE[5]: 盤・手番・持ち駒を持つ局面の土台
internal sealed partial class Position
{
    internal const string Symbols = " PLNSGBRK";
    private readonly Piece[] board;
    private readonly int[,] hands;
    private readonly bool black;
    private int GamePly { get; set; }

    private Position(Piece[] board, int[,] hands, bool black)
    {
        this.board = board;
        this.hands = hands;
        this.black = black;
    }

    public static Position Start() => new(ReadBoard(InitialBoard.Create()), new int[2, 8], true);

    public static Position FromCommand(string[] words)
    {
        var (state, cursor) = ReadCommandStart(words);
        if (cursor < words.Length && words[cursor++] != "moves")
            throw new FormatException("Expected moves after the position.");
        for (; cursor < words.Length; cursor++)
            state = state.Apply(state.FindLegalMove(words[cursor]));
        return state;
    }

    private static (Position State, int Cursor) ReadCommandStart(string[] words)
    {
        if (words is ["startpos", ..])
            return (Start(), 1);
        if (words is ["sfen", var placement, var turn, var inventory, var moveNumber, ..]
            && int.TryParse(moveNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number >= 1)
        {
            var state = ReadSfen(placement, turn, inventory);
            state.GamePly = number - 1;
            return (state, 5);
        }
        throw new FormatException("Expected position startpos or position sfen.");
    }

    private Move FindLegalMove(string usi)
    {
        foreach (var move in LegalMoves())
            if (move.ToUsi() == usi)
                return move;
        throw new FormatException($"Illegal move: {usi}");
    }

    private static Piece[] ReadBoard(Board source)
    {
        var pieces = new Piece[81];
        for (int rank = 0; rank < 9; rank++)
        {
            for (int file = 0; file < 9; file++)
            {
                string token = source[file, rank];
                if (token == ".")
                    continue;
                var kind = ReadPiece(token[^1]);
                if (token[0] == '+')
                    kind = Promoted(kind);
                pieces[rank * 9 + file] = new(kind, char.IsUpper(token[^1]));
            }
        }
        return pieces;
    }

    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        if (turn is not ("b" or "w"))
            throw new FormatException("SFEN requires side b or w.");
        var board = ReadBoard(SfenBoard.Read(placement));
        var hands = new int[2, 8];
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
    public IEnumerable<Move> AllLegalMoves() => LegalMoves();
    public Position After(Move move) => Apply(move);
    internal bool ResearchInCheck => InCheck(black);

    // NODE[16]: 探索が設定した期限を調べる。未設定なら何もしない。
    // 方策が期限を設定しない間は、時間制限を設けない。
    [ThreadStatic] private static long? searchDeadline = null;
    private static void CheckSearchTime()
    {
        if (searchDeadline is long d && System.Diagnostics.Stopwatch.GetTimestamp() >= d)
            throw new TimeoutException("research search budget");
    }
}
