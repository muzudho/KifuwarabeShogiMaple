using System.Text.Json;

// 棋譜を使った学習・評価と、レポートの出力を行う開発用コマンド。
internal static class AvoidPolicyResearch
{
    public static void Run(string[] args)
    {
        // --avoid-policy train|evaluate record.json model.json [report.json]
        if (args.Length is < 4 or > 5 || args[1] is not ("train" or "evaluate"))
            throw new FormatException("--avoid-policy train|evaluate record.json model.json [report.json]");
        bool train = args[1] == "train";
        var model = File.Exists(args[3]) ? AvoidPolicy.Load(args[3]) : train ? new AvoidPolicy() : throw new FileNotFoundException("Policy model required", args[3]);
        using var doc = JsonDocument.Parse(File.ReadAllText(args[2]));
        var record = doc.RootElement;
        var position = record.TryGetProperty("initialSfen", out var sfen)
            ? Position.FromCommand(("sfen " + sfen.GetString()).Split(' ', StringSplitOptions.RemoveEmptyEntries)) : Position.Start();
        var rows = new List<object>();
        double sum = 0, random = 0;
        int measured = 0;
        foreach (var value in record.GetProperty("moves").EnumerateArray())
        {
            var moves = position.AllLegalMoves().ToArray();
            string usi = value.GetString() ?? throw new FormatException("Move must be USI string");
            var matches = moves.Where(m => m.ToUsi() == usi).ToArray();
            if (matches.Length != 1)
                throw new FormatException("Illegal recorded move: " + usi);
            var actual = matches[0];
            var probabilities = model.Probabilities(position, moves);
            var ranked = moves.OrderBy(m => probabilities[m]).ThenBy(m => m.ToUsi(), StringComparer.Ordinal).ToArray();
            int prefix = Array.IndexOf(ranked, actual), n = moves.Length;
            // 同点の順序に実力を見いださないため、同点内の期待順位も記録する。
            int lower = moves.Count(m => probabilities[m] < probabilities[actual]);
            int tied = moves.Count(m => probabilities[m] == probabilities[actual]);
            double expected = lower + (tied - 1) / 2.0;
            if (n > 1)
            {
                sum += expected / (n - 1);
                random += (n - 1) / 2.0;
                measured++;
            }
            rows.Add(new
            {
                ply = rows.Count + 1,
                side = position.BlackToMove ? "black" : "white",
                actualMove = usi,
                legalCount = n,
                correctPrefix = prefix,
                tieAdjustedPrefix = expected,
                randomExpectedPrefix = (n - 1) / 2.0,
                exclusionFraction = n > 1 ? (double?)(expected / (n - 1)) : null,
                ranking = ranked.Select(m => new { move = m.ToUsi(), notPlayedProbability = 1 - probabilities[m] }).ToArray()
            });
            if (train)
                Learn(model, position, moves, actual, probabilities);
            position = position.After(actual);
        }
        string report = JsonSerializer.Serialize(new
        {
            mode = args[1],
            model.Observations,
            measuredPositions = measured,
            meanExclusionFraction = measured > 0 ? (double?)(sum / measured) : null,
            randomBaselineFraction = 0.5,
            randomExpectedPrefixTotal = random,
            rows
        }, new JsonSerializerOptions { WriteIndented = true });
        if (args.Length == 5)
            File.WriteAllText(args[4], report + Environment.NewLine);
        else
            Console.WriteLine(report);
        if (train)
            File.WriteAllText(args[3], JsonSerializer.Serialize(model) + Environment.NewLine);
    }

    private static void Learn(AvoidPolicy model, Position position, IReadOnlyList<Move> moves, Move actual, Dictionary<Move, double> probabilities)
    {
        foreach (var move in moves)
        {
            double delta = 0.05 * ((move == actual ? 1 : 0) - probabilities[move]);
            foreach (var feature in position.PolicyFeatures(move))
                model.Weights[feature] = model.Weights.GetValueOrDefault(feature) + delta;
        }
        model.Observations++;
    }
}
