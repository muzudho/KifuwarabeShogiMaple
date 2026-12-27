var words = args.Length == 0 ? new[] { "startpos" } : args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
var position = Position.FromCommand(words);
var legal = position.AllLegalMoves().ToArray();
var candidates = position.BeginnerCandidates(legal, BeginnerMoveOptions.All);
Console.WriteLine($"legal={legal.Length} candidates={candidates.Length}");
foreach (var move in candidates)
    Console.WriteLine(move.ToUsi());
