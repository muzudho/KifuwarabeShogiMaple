internal class ResignUsiProgram
{
    protected virtual string Name => "Kifuwarabe Shogi Maple Resign";
    protected virtual string ChooseMove() => new ResignPolicy().ChooseMove();

    public void Run()
    {
        while (Console.ReadLine() is { } line)
        {
            var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                continue;
            if (!HandleCommand(words))
                return;
            Console.Out.Flush();
        }
    }

    protected virtual bool HandleCommand(string[] words)
    {
        switch (words[0])
        {
            case "usi":
                Console.WriteLine($"""
                    id name {Name}
                    id author muzudho
                    usiok
                    """);
                break;
            case "isready":
                Console.WriteLine("readyok");
                break;
            case "go":
                if (words.Length > 1 && words[1] == "mate")
                    Console.WriteLine("checkmate notimplemented");
                else
                    Console.WriteLine($"bestmove {ChooseMove()}");
                break;
            case "quit":
                return false;
        }
        return true;
    }
}
