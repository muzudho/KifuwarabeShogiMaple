// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class MaterialGainPolicy : RandomMovePolicy
{
    public MaterialGainPolicy(Position position) : base(position)
    {
        // TODO[Step07-04]-[00]: ■ 実装：前段階の方策に必要な初期化をつなぐ。
        // TODO[Step07-04]-[01]: ・ ヒント：RandomMovePolicyを継承している。コンストラクター宣言のbase呼び出しを確認する。
        // TODO[Step07-04]-[02]: ・ ヒント：前段階で局面を保持できているなら、重複する初期化を追加する必要はない。
        throw new System.NotImplementedException("Step07: MaterialGainPolicy を実装してください。");
    }

    protected override IEnumerable<Move> Candidates()
    {
        // TODO[Step07-05]-[00]: ■ 実装：合法手を駒得で比べ、有望な候補を返す。
        // TODO[Step07-05]-[01]: ・ ヒント：base.Candidates()で合法手を取得し、position.After(move).ResearchEvaluationで１手後を評価できる。
        // TODO[Step07-05]-[02]: ・ ヒント：次は相手の手番なので評価の符号を反転する。同点の候補を残し、候補０個の場合も考える。
        throw new System.NotImplementedException("Step07: Candidates を実装してください。");
    }
}
