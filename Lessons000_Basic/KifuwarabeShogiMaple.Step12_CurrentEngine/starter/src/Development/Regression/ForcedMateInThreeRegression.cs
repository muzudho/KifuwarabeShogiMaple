internal static class ForcedMateInThreeRegression
{
    internal static void Run()
    {
        var cases = new[]
        {
            (Words: "startpos moves 9g9f 3c3d 2h6h 8c8d 9f9e 8d8e 6g6f 8e8f 8g8f 8b8f 9e9d 9c9d 6f6e 8f8g+ 6e6d 6c6d 5g5f 7a7b 4g4f 7b6c 4f4e 8g8b 3g3f P*8f 9i9d 9a9d 4e4d 4c4d 5f5e 8f8g+ P*8c 8b8c P*8d 8c8d 5e5d 6c5d 3f3e 3d3e 7g7f 8g8h 6h8h P*8g P*5b 6a5b 8h7h 5a4b 7f7e 4b3b 7e7d 7c7d 2g2f 8a7c 2f2e 1c1d 2e2d 2c2d 1g1f 7c6e 1f1e 1d1e 1i1e 1a1e P*3c 2b3c 7h7f 1e1h+ 7f2f 8g8h+ 7i8h 8d8h 2f7f 1h2i 7f7h N*6g 5i6h S*5g 6h6g L*6f 6g5f 5d4e 5f4g 4e3f 4g5f B*6g 5f5e 6g4e+ 5e6d 5b6c 6d6e", Off: "8h8i", On: "4e5d"),
            (Words: "startpos moves 9g9f 3c3d 2h6h 9c9d 8g8f 8c8d 6g6f 8d8e 8f8e 8b8e 9f9e P*8f 9e9d 8f8g+ 8h9g 8g9g 8i9g 8e8i+ 9d9c+ 9a9c 9i9h B*8f P*9d 8f7g+ 5i4h 7g6h 6i6h 8i7i B*1e 5a6b 9d9c+ 7i6h L*5h R*8i P*7i 6h7i 5g5f 2b6f 4h3h 7i4i 3h2h", Off: "6f3i+", On: "6f3i"),
            (Words: "startpos moves 9g9f 4a3b 9f9e 7a6b 8g8f 8c8d 7g7f 8d8e 8f8e 8b8e 9e9d 9c9d 7f7e P*8f 9i9d 9a9d 7e7d 8f8g+ 8h6f L*6d 7d7c+ 6b7c 6f7g 3b4b 7g6h P*7h 7i7h 8g7h 6i7h 8e8i+ P*7i N*5e 6g6f 5e4g 5i5h 4g3i+ 4i3i 6d6f P*6g 6f6g+ 7h6g S*7h 7i7h 8i3i L*5b 6a5b 2h1h S*6i 5h4g 3c3d 6g7f 3i4i 4g5f 2b8h+ 1h2h", Off: "6i7h+", On: "G*5e"),
            (Words: "startpos moves 9g9f 3c3d 2h6h 8c8d 9f9e 5a4b 8g8f 8d8e 8f8e 8b8e 9e9d 9c9d 6g6f P*8f 9i9d 9a9d 6f6e 8f8g+ P*8f 8e8d 6e6d 6c6d 8f8e 8d7d 8e8d L*6e P*6f 6e6f 6h7h 9d9h+ 8d8c+ 6f6i+ 5i6i 8g7h 7i7h 9h8h 7h6g R*7i 6i6h 7i4i+ 6g7f", Off: "4i3i", On: "G*7h"),
        };
        foreach (var fixture in cases)
        {
            var state = Position.FromCommand(fixture.Words.Split(' '));
            if (state.BestMove(1000)?.ToUsi() != fixture.Off)
                throw new InvalidOperationException("forced mate default-off regression");
            Verify(state, fixture.On);
            var mirror = Position.FromCommand(("sfen lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL w - 1 moves " +
                string.Join(' ', fixture.Words.Split(' ').Skip(2).Select(Flip))).Split(' '));
            Verify(mirror, null);
            var fallback = state.BestMove(0, checkForcedMateInThree: true);
            if (fallback is null || !state.AllLegalMoves().Contains(fallback.Value))
                throw new InvalidOperationException("forced mate zero-budget legality");
        }
        Console.WriteLine("PASS: forced mate in three, four roots, color reversal, zero budget");
        VerifyTwoReplies();
        VerifyThreeReplies();
        VerifyHistorySafeMate();
        FourReplyMateRegression.Run();
    }

    private static void Verify(Position state, string? expected)
    {
        var move = state.BestMove(1000, checkForcedMateInThree: true);
        if (move is null || (expected is not null && move.Value.ToUsi() != expected) || state.LastDepth != 3 || state.LastScore != 99997)
            throw new InvalidOperationException("forced mate selected move");
        var defending = state.After(move.Value);
        var replies = defending.AllLegalMoves().ToArray();
        if (!defending.ResearchInCheck || replies.Length != 1)
            throw new InvalidOperationException("forced mate requires one legal reply");
        var after = defending.After(replies[0]);
        if (!after.AllLegalMoves().Any(attack => { var target = after.After(attack); return target.ResearchInCheck && !target.AllLegalMoves().Any(); }))
            throw new InvalidOperationException("forced mate final check");
    }

    private static void VerifyTwoReplies()
    {
        var cases = new[]
        {
            (Sfen: "1r7/l2gksg1l/np1spp1p1/3p4p/1P4p2/4PP1K1/+p1+p4P1/2+b5L/9 w rb2g2s3nl5p 106", Expected: "R*3f"),
            (Sfen: "9/l5+B2/1p4+P1+P/1k1pp4/2P4p1/P4P3/1P1PPS1PN/L1GSKG2L/7R1 b RB2G2S3NL5P 106", Expected: "R*7d"),
            (Sfen: "r6n1/2s1ksgbl/1pppg1p2/4p2p1/2PP2P1p/2K1G2P1/1+n4+p2/g8/+l4S3 w rbs2n2l6p 166", Expected: "R*7g"),
            (Sfen: "3s4+L/8G/2+P4+N1/1p2g1k2/P1p2pp2/1P2P4/2P1GPPP1/LBGSK1S2/1N6R b RBS2N2L6P 166", Expected: "R*3c"),
        };
        static bool HasMate(Position state) => state.AllLegalMoves().Any(move =>
        {
            var after = state.After(move);
            return after.ResearchInCheck && !after.AllLegalMoves().Any();
        });

        foreach (var fixture in cases)
        {
            var state = Position.FromCommand(("sfen " + fixture.Sfen).Split(' '));
            var off = state.BestMove(1000, immediateMateFirstPass: true, checkForcedMateInThree: true);
            if (off is null || off.Value.ToUsi() == fixture.Expected || state.LastScore == 99997)
                throw new InvalidOperationException("two-reply mate default-off regression");

            var on = state.BestMove(1000, immediateMateFirstPass: true, checkForcedMateInThree: true,
                checkTwoReplyMateInThree: true);
            if (on is null || on.Value.ToUsi() != fixture.Expected || state.LastDepth != 3 || state.LastScore != 99997)
                throw new InvalidOperationException("two-reply mate selected move");

            var next = state.After(on.Value);
            var replies = next.AllLegalMoves().ToArray();
            if (!next.ResearchInCheck || replies.Length != 2 || replies.Any(reply => !HasMate(next.After(reply))))
                throw new InvalidOperationException("two-reply mate proof");

            var fallback = state.BestMove(0, checkForcedMateInThree: true, checkTwoReplyMateInThree: true);
            if (fallback is null || !state.AllLegalMoves().Contains(fallback.Value))
                throw new InvalidOperationException("two-reply mate zero-budget legality");
        }

        // 実戦の９四角打には、次の着手で詰まない逃げ先が一つある。
        var negative = Position.FromCommand(("sfen " + cases[2].Sfen).Split(' '));
        var attack = negative.AllLegalMoves().Single(move => move.ToUsi() == "B*9d");
        var defended = negative.After(attack);
        var responses = defended.AllLegalMoves().ToArray();
        if (!defended.ResearchInCheck || responses.Length != 2
            || responses.Count(reply => HasMate(defended.After(reply))) != 1)
            throw new InvalidOperationException("two-reply mate negative fixture");

        Console.WriteLine("PASS: two-reply mate, four fixtures, zero budget and partial-proof counterexample");
    }

    private static void VerifyThreeReplies()
    {
        var cases = new[]
        {
            (Sfen: "1+P1k4b/6+B1l/+L7n/5p3/1P5p1/6p1P/3PPPPP1/7R1/1NSGKGSNL b R2G2SNL7P 95", Expected: "L*6d", Negative: "R*6f"),
            (Sfen: "1n4+P1p/k2+B1+L3/6+P1+L/p1L6/L8/2Pp3P1/6P2/7R1/1NSGKGSN1 b RB2G2SN10P 95", Expected: "R*7b", Negative: "9e9d"),
        };
        static bool HasMate(Position state) => state.AllLegalMoves().Any(move =>
        {
            var after = state.After(move);
            return after.ResearchInCheck && !after.AllLegalMoves().Any();
        });
        foreach (var fixture in cases)
        {
            var state = Position.FromCommand(("sfen " + fixture.Sfen).Split(' '));
            var off = state.BestMove(1000, immediateMateFirstPass: true, checkForcedMateInThree: true, checkTwoReplyMateInThree: true);
            if (off is null || state.LastScore == 99997)
                throw new InvalidOperationException("three-reply mate default-off regression");
            var on = state.BestMove(1000, immediateMateFirstPass: true, checkForcedMateInThree: true,
                checkTwoReplyMateInThree: true, checkThreeReplyMateInThree: true);
            if (on is null || on.Value.ToUsi() != fixture.Expected || state.LastDepth != 3 || state.LastScore != 99997)
                throw new InvalidOperationException("three-reply mate selected move");
            var next = state.After(on.Value);
            var replies = next.AllLegalMoves().ToArray();
            if (!next.ResearchInCheck || replies.Length != 3 || replies.Any(reply => !HasMate(next.After(reply))))
                throw new InvalidOperationException("three-reply mate proof");
            var negative = state.After(state.AllLegalMoves().Single(m => m.ToUsi() == fixture.Negative));
            var responses = negative.AllLegalMoves().ToArray();
            if (!negative.ResearchInCheck || responses.Length != 3 || responses.Count(reply => HasMate(negative.After(reply))) != 2)
                throw new InvalidOperationException("three-reply partial-proof counterexample");
            var fallback = state.BestMove(0, checkForcedMateInThree: true, checkTwoReplyMateInThree: true, checkThreeReplyMateInThree: true);
            if (fallback is null || !state.AllLegalMoves().Contains(fallback.Value))
                throw new InvalidOperationException("three-reply mate zero-budget legality");
        }
        Console.WriteLine("PASS: three-reply mate, two fixtures, partial-proof counterexamples and zero budget");
    }

    private static void VerifyHistorySafeMate()
    {
        var words = "startpos moves 9g9f 4a3b 9f9e 1a1b 8g8f 2c2d 8f8e 3b4b 7g7f 5c5d 7f7e 5d5e 8h5e 6a7b 5e6f 9a9b 6f7g 7c7d 7e7d 6c6d 7g5e 7b6b 5e6d 1c1d 6d8b 4c4d 8b7a+ 2a1c 7a8a 3a3b 8a9b 3b4a 9b9c 2d2e 9c8c 6b6a 7d7c+ 4a5b 8c9b 1d1e 9b9a 6a7b 7c7b 3c3d 9a8a 5b6a 7b6a 5a6a 8a9a 2b1a 9a9b 6a5b 9b8a 4b3b 8a9a 3b4b 9a9b P*6c 9b8a 6c6d 8a9a 6d6e 9a9b 5b4c 9b6e 4c5c 9e9d 4b4a 9d9c+ 4a3a 9c9b 5c6c 9i9c+ 3a4b 9b9a 6c5c 9a8a 1e1f 1g1f 4b3b 6e3b 5c5b 8a9a 5b5a 9a9b 5a6a 9b8a 6a5b 8a9a 5b6a 9a9b 3d3e 9b8a 3e3f".Split(' ');
        var state = Position.FromCommand(words, trackRepetitions: true);
        var off = state.BestMove(1000, immediateMateFirstPass: true, scoreQuietFourfoldRepetition: true,
            avoidPerpetualCheckLoss: true, checkForcedMateInThree: true, checkTwoReplyMateInThree: true,
            checkThreeReplyMateInThree: true);
        if (off is null || state.LastScore == 99997)
            throw new InvalidOperationException("history mate default-off regression");
        var on = state.BestMove(1000, immediateMateFirstPass: true, scoreQuietFourfoldRepetition: true,
            avoidPerpetualCheckLoss: true, checkForcedMateInThree: true, checkTwoReplyMateInThree: true,
            checkThreeReplyMateInThree: true, checkMateInThreeWithHistory: true);
        if (on is null || on.Value.ToUsi() != "L*6d" || state.LastDepth != 3 || state.LastScore != 99997)
            throw new InvalidOperationException("history-safe mate selection");
        var counts = new Dictionary<string, int> { ["twice"] = 2, ["thrice"] = 3 };
        if (!Position.IsBeforeFourfold(counts, "twice") || Position.IsBeforeFourfold(counts, "thrice")
            || Position.IsBeforeFourfold(counts, "twice", "twice")
            || Position.IsBeforeFourfold(counts, "twice", null, "twice")
            || !Position.IsBeforeFourfold(counts, "fresh", "fresh"))
            throw new InvalidOperationException("fourfold proof path counting");
        var fallback = state.BestMove(0, checkForcedMateInThree: true, checkThreeReplyMateInThree: true,
            checkMateInThreeWithHistory: true);
        if (fallback is null || !state.AllLegalMoves().Contains(fallback.Value))
            throw new InvalidOperationException("history-safe mate zero-budget legality");
        // 第15局の飛車王手を３回再現し、４回目になる王手候補を除外する。
        const string checkingSfen = "sfen 2+B3+P1p/2+L2+L3/1k4+P1+L/9/3S5/2P4P1/6P2/1R7/1NSGKGSN1 w RB2GS2NL12P 110";
        const string cycle = "8c9b 8h2h 9b8c 2h8h 8c9b 8h2h 9b8c 2h8h 8c9b 8h2h 9b8c";
        var checking = Position.FromCommand(checkingSfen.Split(' '));
        var repeated = Position.FromCommand((checkingSfen + " moves " + cycle).Split(' '), trackRepetitions: true);
        var replay = checking;
        var history = new Dictionary<string, int> { [replay.ResearchKey] = 1 };
        foreach (string usi in cycle.Split(' '))
        {
            replay = replay.After(replay.AllLegalMoves().Single(move => move.ToUsi() == usi));
            history[replay.ResearchKey] = history.GetValueOrDefault(replay.ResearchKey) + 1;
        }
        var forbiddenAttack = repeated.AllLegalMoves().Single(move => move.ToUsi() == "2h8h");
        var forbiddenState = repeated.After(forbiddenAttack);
        if (history.Values.Max() != 3 || forbiddenState.ResearchKey != checking.ResearchKey
            || Position.IsBeforeFourfold(history, forbiddenState.ResearchKey))
            throw new InvalidOperationException("fourth occurrence by a legal checking move");
        var safe = repeated.BestMove(1000, immediateMateFirstPass: true, checkForcedMateInThree: true,
            checkTwoReplyMateInThree: true, checkThreeReplyMateInThree: true, checkMateInThreeWithHistory: true);
        if (safe == null || (repeated.LastScore == 99997 && safe.Value == forbiddenAttack))
            throw new InvalidOperationException("fourth occurrence must not be reported as mate in three");
        Console.WriteLine("""
            PASS: legal repeated checking move cannot be a three-move mate proof
            PASS: history-safe mate, actual repeated-history fixture, fourth-occurrence boundaries and zero budget
            """);
    }

    private static string Flip(string move)
    {
        static string Square(string s) => $"{10 - (s[0] - '0')}{(char)('a' + 'i' - s[1])}";
        return (move[1] == '*' ? move[..2] : Square(move[..2])) + Square(move.Substring(2, 2)) + (move.EndsWith('+') ? "+" : "");
    }
}
