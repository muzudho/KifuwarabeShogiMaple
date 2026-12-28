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
            // TODO[Step05-01]-[00]: ■ 実装：空マスと駒を区別する。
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
        // TODO[Step05-02]-[00]: ■ 実装：配列の位置をUSIのマス表記に変換する。
        throw new System.NotImplementedException("Step05: Square を実装してください。");
    }

    public string ToUsi()
    {
        // TODO[Step05-03]-[00]: ■ 実装：指し手をUSIの文字列にする。
        throw new System.NotImplementedException("Step05: ToUsi を実装してください。");
    }
}
