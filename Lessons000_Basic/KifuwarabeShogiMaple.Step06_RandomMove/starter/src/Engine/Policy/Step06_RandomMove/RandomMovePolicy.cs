// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;
    public RandomMovePolicy(Position position)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step06: RandomMovePolicy を実装してください。");
    }

    protected virtual IEnumerable<Move> Candidates()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step06: Candidates を実装してください。");
    }

    public override string ChooseMove()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }
}
