// NODE[4]: 駒の種類・駒・指し手の型
/// <summary>駒の種類</summary>
internal enum PieceKind
{
    Empty, Pawn, Lance, Knight, Silver, Gold, Bishop, Rook, King, Tokin, PromotedLance, PromotedKnight, PromotedSilver, Horse, Dragon
}

/// <summary>
///     駒
/// </summary>
/// <param name="Kind">駒の種類</param>
/// <param name="Black">先手かどうか</param>
internal readonly record struct Piece(PieceKind Kind, bool Black)
{
    public bool Exists => Kind != PieceKind.Empty;
}

/// <summary>
///     指し手
/// </summary>
/// <param name="From">移動元</param>
/// <param name="To">移動先</param>
/// <param name="Drop">打つ駒の種類</param>
/// <param name="Promote">成るかどうか</param>
internal readonly record struct Move(int From, int To, PieceKind Drop = PieceKind.Empty, bool Promote = false)
{
    private static string Square(int index) => $"{9 - index % 9}{(char)('a' + index / 9)}";

    public string ToUsi() => Drop == PieceKind.Empty
        ? Square(From) + Square(To) + (Promote ? "+" : "")
        : $"{Position.Symbols[(int)Drop]}*{Square(To)}";
}
