// Step04: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
// この段階は駒の配置だけを読む。手番・持ち駒・指し手の合法性はまだ扱わない。
internal static class SfenBoard
{
    /// <summary>指定された配置の盤を作るために、SFENの盤面部分を読み取ります。</summary>
    /// <param name="placement">
    ///     <pre>
    ///         SFENの盤面部分だけ。
    ///
    ///         例：「9/9/9/9/9/9/9/9/9」。
    ///         手番・持ち駒・手数は含めません。
    ///     </pre>
    /// </param>
    /// <returns>指定配置の新しい盤。書式が不正なら、FormatExceptionで呼び出し側へ知らせます。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい盤を作ります。
    ///         入力文字列は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    public static Board Read(string placement)
    {
        // TODO[Step04-01]-[00]: ■ 実装：SFENの盤面文字列を読み、盤のマスに駒を配置する。
        throw new System.NotImplementedException("Step04: Read を実装してください。");
    }
}
