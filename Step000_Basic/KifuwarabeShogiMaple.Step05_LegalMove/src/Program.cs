var words = args.Length == 0 ? new[] { "startpos" } : args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
var position = Position.FromCommand(words);
foreach (var move in position.AllLegalMoves())
    Console.WriteLine(move.ToUsi());
