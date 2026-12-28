// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;
    public RandomMovePolicy(Position position)
    {
        // 準備済み[Step06-01]：方策のために局面を保持する初期化。（実装不要）
        this.position = position;
    }

    protected virtual IEnumerable<Move> Candidates()
    {
        // 準備済み[Step06-02]：後の方策が候補を差し替えるための入口。（実装不要）
        return position.AllLegalMoves();
    }

    /// <summary>通信側へ次の１手を返すために、候補からランダムに選びます。</summary>
    /// <returns>通信側へ渡す１手または投了のUSI応答値。コマンド名を付けて送るのは通信側の担当です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：乱数を使用します。
    ///         保持する局面は進めず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「候補を選ぶ方策」。
    ///     </pre>
    /// </remarks>
    public override string ChooseMove()
    {
        // TODO[Step06-03]-[00]: ■ 実装：候補からランダムに選び、候補がなければ投了する。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }
}
