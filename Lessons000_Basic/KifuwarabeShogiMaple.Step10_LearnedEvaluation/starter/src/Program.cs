using System.Globalization;

var words = args.Length == 0 ? new[] { "startpos" } : args[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);
var position = Position.FromCommand(words);
string path = args.Length > 1 ? args[1] : Path.Combine(AppContext.BaseDirectory, "ExampleData", "sample-policy.json");
var model = AvoidPolicy.Load(path);
var moves = position.AllLegalMoves().ToArray();
var probabilities = model.Probabilities(position, moves);
var penalties = model.Penalties(position, moves);
foreach (var move in moves)
    Console.WriteLine($"{move.ToUsi()} probability={probabilities[move].ToString("F6", CultureInfo.InvariantCulture)} penalty={penalties[move]}");
