internal static class QuietFourfoldRegression
{
    // 2026-12-18 ローカルリーグ第35局。90手後は先手優位、91手後は後手が千日手にできる。
    internal static void Run()
    {
        string[] moves = """
        9g9f 9a9b 9f9e 7a7b 8g8f 6a7a 8f8e 7a6a 7g7f 5a6b
        7f7e 6a7a 6g6f 7a6a 6f6e 6a7a 5g5f 7a6a 5f5e 6a7a
        4g4f 7a6a 4f4e 6a7a 3g3f 7a6a 3f3e 6a7a 2g2f 7a6a
        2f2e 6a7a 2e2d 2c2d 2h2d 4a5b 2d2c+ 7a6a 2c2e 6a7a
        3e3d 7a6a 3d3c 2a3c 2e3d 6a7a 3d3e 7a6a 4e4d 6a7a
        4d4c 5b4c 3e2d 6b6a 2d2c 7a6b 2c2f 6a7a 2f2d 7a6a
        2d2c 6a7a 2c2f 7a6a 2f2d 6a7a 2d2c 7a6a 2c2f 6a7a
        2f2d 7a6a 2d2c 6a7a 2c2f 7a6a 2f2d 6a7a 2d2c 7a6a
        2c2f 6a7a 2f2d 7a6a 2d2c 6a7a 2c2f 7a6a 2f2d 6a7a
        2d2c 7a6a
        """.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        Position Root(int ply, bool track) =>
            Position.FromCommand(new[] { "startpos", "moves" }.Concat(moves.Take(ply)).ToArray(), track);
        var before = Root(90, true);
        var draw = before.BestMove(1000, scoreQuietFourfoldRepetition: true);
        if (draw is null || before.LastTimedOut || before.LastScore <= 0 || draw.Value.ToUsi() is "2d2c" or "2d2f")
            throw new Exception("Advance while the position is favourable");
        var defender = Root(91, true);
        var chosen = defender.BestMove(1000, scoreQuietFourfoldRepetition: true);
        if (chosen?.ToUsi() != "7a6a" || defender.LastScore != 0 || defender.LastTimedOut)
            throw new Exception("A completed quiet repetition is a draw");
        var old = Root(91, false);
        var off = old.BestMove(1000);
        if (off is null || !old.AllLegalMoves().Contains(off.Value))
            throw new Exception("The disabled option must retain a legal move");
        var early = Root(20, true);
        var earlyOff = Root(20, false);
        var a = early.BestMove(1000, scoreQuietFourfoldRepetition: true);
        var b = earlyOff.BestMove(1000);
        if (a != b || early.LastScore != earlyOff.LastScore || early.LastTimedOut || earlyOff.LastTimedOut)
            throw new Exception("Ordinary position was changed");
        Console.WriteLine("PASS: quiet third/fourth repetition, opponent reply, and ordinary position");
    }
}
