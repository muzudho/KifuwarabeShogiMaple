var words = args.Length == 0 ? new[] { "startpos" } : args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
var position = Position.FromCommand(words, trackRepetitions: true);
if (args.Length > 1)
    Position.Policy = AvoidPolicy.Load(args[1]);
var move = position.BestMove();
Console.WriteLine("bestmove " + (move?.ToUsi() ?? "resign"));
Console.WriteLine($"depth={position.LastDepth} nodes={position.LastNodes} score={position.LastScore} timedOut={position.LastTimedOut}");
