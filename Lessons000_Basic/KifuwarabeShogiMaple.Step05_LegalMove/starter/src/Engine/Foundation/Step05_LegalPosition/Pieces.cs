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
    /// <summary>駒の移動や駒取りを調べるために、このマスに駒があるかを返します。</summary>
    /// <value>駒があればtrue、空マスならfalse。</value>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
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
    /// <summary>指し手をUSI表記にするために、盤の配列位置をマスの文字列へ変換します。</summary>
    /// <param name="index">盤の格納位置0～80。0が9a、80が1i。</param>
    /// <returns>指し手の文字列に組み込むUSIのマス表記。空白や改行は含めません。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static string Square(int index)
    {
        // TODO[Step05-02]-[00]: ■ 実装：配列の位置をUSIのマス表記に変換する。
        throw new System.NotImplementedException("Step05: Square を実装してください。");
    }

    /// <summary>選んだ指し手を通信側で送れるように、USI表記の文字列へ変換します。</summary>
    /// <returns>通信側へ渡す、この指し手のUSI表記。通信側がコマンド名を付けるので、ここでは改行も付けません。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    public string ToUsi()
    {
        // TODO[Step05-03]-[00]: ■ 実装：指し手をUSIの文字列にする。
        throw new System.NotImplementedException("Step05: ToUsi を実装してください。");
    }
}
