internal sealed class MaterialGainPolicy : RandomMovePolicy
{
    public MaterialGainPolicy(Position position) : base(position)
    {
    }

    protected override IEnumerable<Move> Candidates()
    {
        var candidates = base.Candidates().ToArray();
        if (candidates.Length == 0)
            return candidates;

        // 指した後は相手の手番なので、相手側から見た点数の符号を反転する。
        int Score(Move move) => -position.After(move).ResearchEvaluation;
        int best = candidates.Max(Score);
        return candidates.Where(move => Score(move) == best);
    }
}
