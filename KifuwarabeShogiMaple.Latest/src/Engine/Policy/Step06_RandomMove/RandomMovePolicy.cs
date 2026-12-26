internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;

    public RandomMovePolicy(Position position)
    {
        this.position = position;
    }

    protected virtual IEnumerable<Move> Candidates() => position.AllLegalMoves();

    public override string ChooseMove()
    {
        var candidates = Candidates().ToArray();
        if (candidates.Length == 0)
            return base.ChooseMove();
        return candidates[Random.Shared.Next(candidates.Length)].ToUsi();
    }
}
