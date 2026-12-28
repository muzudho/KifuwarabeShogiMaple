// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;
    public RandomMovePolicy(Position position)
    {
        // TODO[Step06-01]-[00]: ■ 実装：受け取った局面を、方策が使うフィールドに保持する。
        throw new System.NotImplementedException("Step06: RandomMovePolicy を実装してください。");
    }

    protected virtual IEnumerable<Move> Candidates()
    {
        // TODO[Step06-02]-[00]: ■ 実装：現在の局面から合法手を集める。
        throw new System.NotImplementedException("Step06: Candidates を実装してください。");
    }

    public override string ChooseMove()
    {
        // TODO[Step06-03]-[00]: ■ 実装：候補からランダムに選び、候補がなければ投了する。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }
}
