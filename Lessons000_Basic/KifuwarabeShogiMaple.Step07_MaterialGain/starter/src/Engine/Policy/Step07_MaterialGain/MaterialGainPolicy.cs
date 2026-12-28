// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class MaterialGainPolicy : RandomMovePolicy
{
    public MaterialGainPolicy(Position position) : base(position)
    {
        // TODO[Step07-04]-[00]: ■ 実装：前段階の方策に必要な初期化をつなぐ。
        throw new System.NotImplementedException("Step07: MaterialGainPolicy を実装してください。");
    }

    protected override IEnumerable<Move> Candidates()
    {
        // TODO[Step07-05]-[00]: ■ 実装：合法手を駒得で比べ、有望な候補を返す。
        throw new System.NotImplementedException("Step07: Candidates を実装してください。");
    }
}
