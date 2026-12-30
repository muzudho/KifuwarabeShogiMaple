internal static class SfenBoardExample
{
    /// <summary>SFENから盤を受け取り、その盤を表示します。</summary>
    /// <param name="placement">
    ///     <pre>
    ///         SFENの盤面部分。
    ///
    ///         例：「4k4/9/9/9/9/9/9/9/4K4」。
    ///     </pre>
    /// </param>
    /// <remarks>
    ///     <pre>
    ///         副作用：盤を標準出力に表示します。
    ///         不正な入力はパーサーからFormatExceptionで知らされます。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    public static void Show(string placement)
    {
        // TODO[Step04-06]-[00]: ■ 実装：SFENを完成済みの部品で読み、返された盤を表示する。
        // 実装要件：SfenBoard.Read(placement)を呼び、返されたBoardを変数で受け取る。
        // 実装要件：受け取ったBoardをBoardText.Printへ渡す。パース処理や盤への駒の配置は実装しない。
        throw new System.NotImplementedException("Step04: Show を実装してください。");
    }
}
