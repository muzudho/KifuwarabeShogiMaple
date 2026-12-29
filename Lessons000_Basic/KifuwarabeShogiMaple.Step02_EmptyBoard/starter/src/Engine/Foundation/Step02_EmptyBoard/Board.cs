// Step02: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class Board
{
    private readonly string[] squares = new string[81];
    /// <summary>駒の配置を保存できるように、81マスが空の盤を作ります。</summary>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しく作る盤の81マスを初期化します。
    ///         出力は行いません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「盤の格納と表示」。
    ///     </pre>
    /// </remarks>
    public Board()
    {
        // TODO[Step02-01]-[00]: ■ 実装：盤の81マスを、すべて駒なしにする。
        // 補足：盤の配列 squares は用意済みです。新しく配列を作る必要はありません。
        // 補足：squares のすべての要素に「駒がない状態」を設定してください。
        // 補足：駒がない状態を表す値は、仕様参照先「盤の格納と表示」で確認してください。
        throw new System.NotImplementedException("Step02: Board を実装してください。");
    }

    public string this[int file, int rank]
    {
        get
        {
            // 準備済み[Step02-03]：盤の格納先を読むためのアクセサー。（実装不要）
            return squares[Index(file, rank)];
        }

        set
        {
            // 準備済み[Step02-04]：盤の格納先へ書くためのアクセサー。（実装不要）
            squares[Index(file, rank)] = value;
        }
    }

    /// <summary>指定したマスを読み書きするために、筋・段を配列の位置へ変換します。</summary>
    /// <param name="file">９筋側を0、１筋側を8とする列番号。0～8。</param>
    /// <param name="rank">a段を0、i段を8とする行番号。0～8。</param>
    /// <returns>呼び出し側が盤の配列を読み書きするための位置（0～80）。座標が範囲外なら例外で知らせます。</returns>
    /// <example>
    ///     <pre>
    ///         file=0, rank=0 のとき、戻り値は0（９筋のa段）。
    ///         file=1, rank=0 のとき、戻り値は1（８筋のa段）。
    ///         file=8, rank=8 のとき、戻り値は80（１筋のi段）。
    ///     </pre>
    /// </example>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「盤の格納と表示」。
    ///     </pre>
    /// </remarks>
    private static int Index(int file, int rank)
    {
        // TODO[Step02-02]-[00]: ■ 実装：筋と段を配列の位置に変換する。
        throw new System.NotImplementedException("Step02: Index を実装してください。");
    }
}
