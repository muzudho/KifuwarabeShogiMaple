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
