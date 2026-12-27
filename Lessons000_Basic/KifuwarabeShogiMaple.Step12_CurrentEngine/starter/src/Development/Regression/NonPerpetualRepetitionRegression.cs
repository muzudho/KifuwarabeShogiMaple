internal static class NonPerpetualRepetitionRegression
{
    internal static void Run()
    {
        // 第52局114手後。111手目に単発の王手が混じり、四回目は通常の千日手になる。
        string[] words = ("startpos moves 9g9f 9a9b 9f9e 7a7b 8g8f 6a7a 8f8e 7a6a 7g7f 4c4d 8h4d 6a7a 4d5c+ 7a6a 5c4c 6a7a 4c2a 7a6a 2a4c 6a7a 4c2a 7a6a 2a4c 6a7a 4c2a 7a6a 2a4c 6a7a 4c5c 7a6b 5c4c 1a1b 4c2a 5a6a 2a1b 6a7a 1b2c 2b1a 2c4a 3a2b 4a5a 7b6a 5a4a 6c6d 4a5a 6b7b 5a4a 7a6b 4a4b 7b7a 4b6d 7a7b 6d4b 3c3d 4b4a 6b7a 4a5a 6a5b 5a5b 7b6b 5b3d 7a7b 3d1b 7b7a 1b2a 7a6a 2a3b 6a7a 3b4a 7a6a 4a4b 6a7a 4b5a 6b6c 5a4a 6c6b 4a5a 6b6c 5a4a 6c6b 4a5a 6b6c 5a4a 6c6b 4a4b 7a6a 4b3b 6a7a 3b4a 7a6a 4a4b 6a7a 4b4a 7a6a 4a4b 6a7a 4b3b 7a6a 3b2a 6a7a 2a3b 7a6a 3b2a 6a7a 2a3b 7a6a 3b2a 6a7a 2a1b 7a6a 1b3d 6a7a 3d1b 7a6a").Split(' ');
        var old = Position.FromCommand(words, true);
        var candidate = Position.FromCommand(words, true);
        var before = old.BestMove(1000, scoreQuietFourfoldRepetition: true);
        var after = candidate.BestMove(1000, scoreQuietFourfoldRepetition: true, scoreNonPerpetualFourfoldRepetition: true);
        if (before?.ToUsi() != "1b2a" || after?.ToUsi() != "1b3d" || candidate.LastScore <= 0 || candidate.LastTimedOut)
            throw new Exception("An isolated check must not hide an ordinary fourfold repetition.");
        var ordinaryOnly = Position.FromCommand(words, true);
        if (ordinaryOnly.BestMove(1000, scoreNonPerpetualFourfoldRepetition: true)?.ToUsi() != "1b3d")
            throw new Exception("The new option must work independently of quiet repetition scoring.");
        string cycle = "sfen 4k4/9/4R4/9/9/9/9/9/K8 w - 1 moves 5a4a 5c4c 4a5a 4c5c 5a4a 5c4c 4a5a 4c5c 5a4a 5c4c 4a5a";
        var checkingOff = Position.FromCommand(cycle.Split(' '), true);
        var checkingOn = Position.FromCommand(cycle.Split(' '), true);
        var a = checkingOff.BestMove(1000, avoidPerpetualCheckLoss: true);
        var b = checkingOn.BestMove(1000, avoidPerpetualCheckLoss: true, scoreNonPerpetualFourfoldRepetition: true);
        if (a != b || checkingOff.LastScore != checkingOn.LastScore || b?.ToUsi() == "4c5c")
            throw new Exception("Continuous checking must remain a loss, not an ordinary draw.");
        Console.WriteLine("PASS: mixed-check ordinary repetition, independent option, continuous-check exclusion");
    }
}
