using System.Text.Json;
internal static class PerpetualResearch
{
    internal static void Run(string? recordsDirectory = null)
    {
        var cases = new[]{
        (Name:"checking-fourth", Sfen:"4k4/9/4R4/9/9/9/9/9/K8 w - 1", Cycle:new[]{"5a4a","5c4c","4a5a","4c5c"}, Before:11, Expected:"4c5c"),
        (Name:"reply-fourth", Sfen:"4k4/9/5R3/9/9/9/9/9/K8 b - 1", Cycle:new[]{"4c5c","5a4a","5c4c","4a5a"}, Before:10, Expected:"5c4c"),
        (Name:"interrupt", Sfen:"4k4/4p4/5R3/9/9/9/9/9/K8 b - 1", Cycle:new[]{"4c5c","5a4a","5c4c","4a5a"}, Before:10, Expected:""),
        (Name:"not-fourth", Sfen:"4k4/9/5R3/9/9/9/9/9/K8 b - 1", Cycle:new[]{"4c5c","5a4a","5c4c","4a5a"}, Before:6, Expected:"")};
        static string RotateMove(string move)
        {
            return $"{10 - (move[0] - '0')}{(char)('a' + 'i' - move[1])}{10 - (move[2] - '0')}{(char)('a' + 'i' - move[3])}";
        }
        static string RotateSfen(string sfen)
        {
            var words = sfen.Split(' ');
            var ranks = words[0].Split('/').Reverse().Select(rank =>
                new string(rank.Reverse().Select(c => char.IsUpper(c) ? char.ToLowerInvariant(c) : char.ToUpperInvariant(c)).ToArray()));
            return string.Join('/', ranks) + " " + (words[1] == "b" ? "w" : "b") + " - 1";
        }
        cases = cases.Concat(cases.Select(item => (
            Name: item.Name + "-reversed", Sfen: RotateSfen(item.Sfen),
            Cycle: item.Cycle.Select(RotateMove).ToArray(), Before: item.Before,
            Expected: item.Expected.Length == 0 ? "" : RotateMove(item.Expected)))).ToArray();
        foreach (var item in cases)
        {
            var sequence = Enumerable.Range(0, item.Before).Select(i => item.Cycle[i % 4]);
            var position = Position.FromCommand(("sfen " + item.Sfen + " moves " + string.Join(" ", sequence)).Split(' '), trackRepetitions: true);
            var rejected = position.PerpetualCheckLossMoves().Select(m => m.ToUsi()).ToArray();
            if (item.Expected != "" && !rejected.Contains(item.Expected))
                throw new Exception(item.Name + " missing expected move");
            if (item.Expected == "" && rejected.Length != 0)
                throw new Exception(item.Name + " unexpectedly rejected");
            foreach (bool enabled in new[] { false, true })
            {
                var allowed = position.RootMoves(enabled).Select(m => m.ToUsi()).ToArray();
                if (enabled && item.Expected != "" && allowed.Contains(item.Expected))
                    throw new Exception("Excluded move returned");
                foreach (int limit in new[] { 0, 200 })
                {
                    var best = position.BestMove(limit, avoidPerpetualCheckLoss: enabled);
                    if (best is null || !(limit == 0 ? position.AllLegalMoves().Select(m => m.ToUsi()).Contains(best.Value.ToUsi()) : allowed.Contains(best.Value.ToUsi())))
                        throw new Exception("Bad move");
                    Console.WriteLine(JsonSerializer.Serialize(new
                    {
                        item.Name,
                        enabled,
                        limit,
                        rejected,
                        legal = allowed.Length,
                        selected = best.Value.ToUsi(),
                        timedOut = position.LastTimedOut
                    }));
                }
            }
        }
        if (recordsDirectory == null)
            return;
        int roots = 0, exactOff = 0, changed = 0, exclusions = 0, timeouts = 0;
        long maxOverhead = 0;
        foreach (var path in Directory.GetFiles(recordsDirectory, "*.json"))
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            var moves = doc.RootElement.GetProperty("moves").EnumerateArray().Select(x => x.GetString()!).ToArray();
            for (int ply = 0; ply < moves.Length; ply += 3)
            {
                var command = new[] { "startpos", "moves" }.Concat(moves.Take(ply)).ToArray();
                var off = Position.FromCommand(command);
                var on = Position.FromCommand(command, trackRepetitions: true);
                var a = off.AllLegalMoves().Select(m => m.ToUsi()).ToArray();
                var b = on.RootMoves(true).Select(m => m.ToUsi()).ToArray();
                if (!a.Contains(moves[ply]))
                    throw new Exception("Illegal recorded move");
                if (!a.SequenceEqual(off.RootMoves(false).Select(m => m.ToUsi())))
                    throw new Exception("Off altered legal roots");
                exclusions += a.Length - b.Length;
                if (ply % 12 == 0)
                {
                    var timer = System.Diagnostics.Stopwatch.StartNew();
                    var bestOff = off.BestMove(100);
                    timer.Stop();
                    long offMs = timer.ElapsedMilliseconds;
                    timer.Restart();
                    var bestOn = on.BestMove(100, avoidPerpetualCheckLoss: true);
                    timer.Stop();
                    maxOverhead = Math.Max(maxOverhead, timer.ElapsedMilliseconds - offMs);
                    if (bestOff is null || bestOn is null || !a.Contains(bestOff.Value.ToUsi()) || !a.Contains(bestOn.Value.ToUsi()))
                        throw new Exception("Illegal generated move");
                    if (!off.LastTimedOut && !on.LastTimedOut)
                    {
                        exactOff++;
                        if (bestOff != bestOn)
                            changed++;
                    }
                    else
                        timeouts++;
                }
                roots++;
            }
        }
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            roots,
            exactOff,
            changed,
            exclusions,
            timeouts,
            maxOverhead
        }));
    }
}
