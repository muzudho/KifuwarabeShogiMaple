using System.Text.Json;

// NODE[12]: 学習済みの重みを候補評価へ使う
// 対局中に使うモデルの読込と候補評価。学習・検証は Development/Research を参照。
internal sealed class AvoidPolicy
{
    public int Version { get; set; } = 1;
    public long Observations
    {
        get; set;
    }
    public Dictionary<string, double> Weights { get; set; } = new();
    public static AvoidPolicy Load(string path)
    {
        var model = JsonSerializer.Deserialize<AvoidPolicy>(File.ReadAllText(path)) ?? throw new FormatException("Empty policy");
        if (model.Version != 1 || model.Weights is null || model.Weights.Values.Any(v => !double.IsFinite(v)))
            throw new FormatException("Invalid policy");
        return model;
    }
    public Dictionary<Move, double> Probabilities(Position position, IReadOnlyList<Move> moves)
    {
        var scores = moves.ToDictionary(m => m, m => position.PolicyFeatures(m).Sum(f => Weights.GetValueOrDefault(f)));
        if (scores.Count == 0)
            return scores;
        double max = scores.Values.Max(), total = 0;
        foreach (var move in moves)
            total += scores[move] = Math.Exp(scores[move] - max);
        foreach (var move in moves)
            scores[move] /= total;
        return scores;
    }
    public Dictionary<Move, int> Penalties(Position position, IReadOnlyList<Move> moves)
    {
        var probabilities = Probabilities(position, moves);
        if (probabilities.Count == 0)
            return new();
        double max = probabilities.Values.Max();
        return probabilities.ToDictionary(p => p.Key, p => (int)Math.Round(Math.Max(-100, 20 * Math.Log(Math.Max(p.Value, 1e-300) / max))));
    }
}
