// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private static readonly int[] PieceValues = [0, 100, 300, 320, 450, 550, 800, 1000, 0, 550, 550, 550, 550, 1000, 1200];
    internal int ResearchEvaluation
    {
        get
        {
            // 準備済み[Step07-02]：評価関数の結果を公開するだけの取り次ぎ。（実装不要）
            return Material(black);
        }
    }

    // 子局面を評価せず、手の捕獲・成り情報だけで順序を決める。
    /// <summary>探索で候補を調べる順番を決めるために、駒取り・成りの点数を返します。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>探索で候補を並べ替えるための点数。１手後の局面全体を評価した点数ではありません。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒の価値と評価」。
    ///     </pre>
    /// </remarks>
    internal int ResearchOrderScore(Move move)
    {
        // TODO[Step07-03]-[00]: ■ 実装：捕獲する駒と成りの情報から、候補の並べ替え用の点数を求める。
        throw new System.NotImplementedException("Step07: ResearchOrderScore を実装してください。");
    }

    /// <summary>指し手の良し悪しを比べるために、指定した側の駒の損得を点数にします。</summary>
    /// <param name="own">評価する側。先手ならtrue、後手ならfalse。</param>
    /// <returns>指定側から見た自分－相手の駒の価値。自分が得なら正。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒の価値と評価」。
    ///     </pre>
    /// </remarks>
    private int Material(bool own)
    {
        // TODO[Step07-01]-[00]: ■ 実装：指定した側から見た駒の損得を点数にする。
        throw new System.NotImplementedException("Step07: Material を実装してください。");
    }
}
