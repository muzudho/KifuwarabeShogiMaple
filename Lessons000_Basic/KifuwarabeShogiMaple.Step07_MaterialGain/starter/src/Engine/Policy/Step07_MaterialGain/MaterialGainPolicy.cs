// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class MaterialGainPolicy : RandomMovePolicy
{
    public MaterialGainPolicy(Position position) : base(position)
    {
        // 準備済み[Step07-04]：継承元への初期化の接続。（実装不要）
    }

    /// <summary>最後のランダム選択へ渡す前に、駒得の点数が最も高い候補へ絞ります。</summary>
    /// <returns>駒得の最高点に並ぶ候補すべて。呼び出し側が最後に１手をランダムに選びます。合法手なしなら空です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒の価値と評価」。
    ///     </pre>
    /// </remarks>
    protected override IEnumerable<Move> Candidates()
    {
        // TODO[Step07-05]-[00]: ■ 実装：合法手を駒得で比べ、有望な候補を返す。
        throw new System.NotImplementedException("Step07: Candidates を実装してください。");
    }
}
