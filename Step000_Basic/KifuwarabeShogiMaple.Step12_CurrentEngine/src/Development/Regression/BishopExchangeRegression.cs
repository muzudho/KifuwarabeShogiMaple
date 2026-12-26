internal static class BishopExchangeRegression
{
    public static void Run()
    {
        var board = Position.FromCommand("startpos moves 9g9f 9a9b 9f9e 7a7b 8g8f 6a7a 8f8e 7a6a 7g7f".Split(' '));
        var ordinary = board.BestMove(1000);
        var reviewed = board.BestMove(1000, reviewBishopExchange: true);
        if (ordinary?.ToUsi() != "4c4d" || reviewed?.ToUsi() != "3c3d" || board.LastDepth != 4 || board.LastScore != 0)
            throw new InvalidOperationException("bishop exchange regression");
        var reverse = Position.FromCommand("sfen lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL w - 1 moves 1c1d 1i1h 1d1e 3i3h 2c2d 4i3i 2d2e 3i4i 3c3d".Split(' '));
        if (reverse.BestMove(1000, reviewBishopExchange: true)?.ToUsi() != "7g7f" || reverse.LastDepth != 4)
            throw new InvalidOperationException("bishop exchange color reversal");
        // 通常候補が歩打ち・香の移動である実戦反例は発動対象外。
        foreach (var fixture in new[]
        {
            (Moves: "7g7f 5a6b 2g2f 9a9b 2f2e 7a7b 2e2d 2c2d 2h2d", Expected: "P*2c"),
            (Moves: "9g9f 9c9d 8g8f 3c3d 2h6h 4c4d 8f8e 8b4b 7g7f", Expected: "9a9b")
        })
        {
            var caseBoard = Position.FromCommand(("startpos moves " + fixture.Moves).Split(' '));
            var ordinaryMove = caseBoard.BestMove(1000);
            var reviewedMove = caseBoard.BestMove(1000, reviewBishopExchange: true);
            if (ordinaryMove?.ToUsi() != fixture.Expected || reviewedMove != ordinaryMove || caseBoard.LastDepth != 2)
                throw new InvalidOperationException("bishop exchange narrow gate regression");
        }
        var fallback = board.BestMove(0, reviewBishopExchange: true);
        if (fallback is null || !board.AllLegalMoves().Contains(fallback.Value) || !board.LastTimedOut)
            throw new InvalidOperationException("bishop exchange short deadline");
        Console.WriteLine("PASS: bishop exchange, color reversal, and zero-budget legality");
    }
}
