using System.Globalization;

internal sealed partial class Position
{
    private const string StartSfen = "lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL";
    internal const string Symbols = " PLNSGBRK";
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
    public IEnumerable<Move> AllLegalMoves() => LegalMoves();
    public Position After(Move move) => Apply(move);
}
