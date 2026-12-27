string command = args.Length == 0
    ? "sfen 4k4/9/9/9/9/9/9/9/4K4 b - 1 moves 5i4i 5a4a 4i5i 4a5a"
    : args[0];
var position = Position.FromCommand(command.Split(' ', StringSplitOptions.RemoveEmptyEntries), trackRepetitions: true);
var history = position.RepetitionHistory;
for (int i = 0; i < history.Count; i++)
{
    var entry = history[i];
    int occurrence = history.Take(i + 1).Count(previous => previous.Key == entry.Key);
    string mover = entry.MoverBlack is null ? "start" : entry.MoverBlack.Value ? "black" : "white";
    Console.WriteLine($"{i}: occurrence={occurrence} mover={mover} check={entry.Check}");
}
