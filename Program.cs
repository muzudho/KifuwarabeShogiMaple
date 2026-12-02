using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var position = Position.Start();
string? pending = null;
while (Console.ReadLine() is { } line)
{
    var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    if (words.Length == 0) continue;
    switch (words[0])
    {
        case "usi":
            Console.WriteLine("id name Kifuwarabe Shogi Maple v0.1.0");
            Console.WriteLine("id author muzudho");
            Console.WriteLine("usiok");
            break;
        case "isready":
            Console.WriteLine("readyok");
            break;
        case "usinewgame":
            position = Position.Start();
            pending = null;
            break;
        case "position":
            try
            {
                position = Position.FromCommand(words[1..]);
                pending = null;
            }
            catch (FormatException error)
            {
                Console.WriteLine("info string " + error.Message);
            }
            break;
        case "go":
            if (words.Length > 1 && words[1] == "mate")
            {
                Console.WriteLine("checkmate notimplemented");
                break;
            }
            var move = position.BestMove();
            pending = "bestmove " + (move?.ToUsi() ?? "resign");
            if (!words.Contains("infinite") && !words.Contains("ponder"))
                PublishBestMove();
            break;
        case "ponderhit":
        case "stop":
            PublishBestMove();
            break;
        case "gameover":
            pending = null;
            break;
        case "quit":
            return;
    }
    Console.Out.Flush();
}

void PublishBestMove()
{
    if (pending is null) return;
    Console.WriteLine(pending);
    pending = null;
}
