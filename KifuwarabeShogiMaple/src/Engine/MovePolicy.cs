// NODE[7]: 着手方策の土台。指し手なしを投了として返す。
internal class ResignPolicy
{
    public virtual string ChooseMove() => "resign";
}

// NODE[8]: 土台へ合法手からのランダム選択を追加する。
internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;
    private readonly IEnumerable<Move>? preparedCandidates;

    public RandomMovePolicy(Position position, IEnumerable<Move>? candidates = null)
    {
        this.position = position;
        preparedCandidates = candidates;
    }

    // 通信側ですでに作戦を反映した候補を用意した場合は、その候補を使う。
    protected virtual IEnumerable<Move> Candidates() => preparedCandidates ?? position.AllLegalMoves();

    public override string ChooseMove() => SelectMove()?.ToUsi() ?? base.ChooseMove();

    public virtual Move? SelectMove()
    {
        var candidates = Candidates().ToArray();
        if (candidates.Length == 0)
            return null;
        return candidates[Random.Shared.Next(candidates.Length)];
    }
}

// NODE[9]: ランダム選択を残し、候補を駒得最大の手へ絞る処理を追加する。
internal sealed class MaterialGainPolicy : RandomMovePolicy
{
    public MaterialGainPolicy(Position position, IEnumerable<Move>? candidates = null) : base(position, candidates)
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
