// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
/// <summary>駒の種類</summary>
internal enum PieceKind
{
    Empty,
    Pawn,
    Lance,
    Knight,
    Silver,
    Gold,
    Bishop,
    Rook,
    King,
    Tokin,
    PromotedLance,
    PromotedKnight,
    PromotedSilver,
    Horse,
    Dragon
}

/// <summary>
///     駒
/// </summary>
/// <param name = "Kind">駒の種類</param>
/// <param name = "Black">先手かどうか</param>
internal readonly record struct Piece(PieceKind Kind, bool Black)
{
    public bool Exists
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step05: Exists を実装してください。");
        }
    }
}

/// <summary>
///     指し手
/// </summary>
/// <param name = "From">移動元</param>
/// <param name = "To">移動先</param>
/// <param name = "Drop">打つ駒の種類</param>
/// <param name = "Promote">成るかどうか</param>
internal readonly record struct Move(int From, int To, PieceKind Drop = PieceKind.Empty, bool Promote = false)
{
    private static string Square(int index)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Square を実装してください。");
    }

    public string ToUsi()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: ToUsi を実装してください。");
    }
}
