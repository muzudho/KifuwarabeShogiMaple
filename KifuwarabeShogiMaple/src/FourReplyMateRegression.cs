internal static class FourReplyMateRegression
{
    // 2026-12-21 第28局。大きな駒得があり、四応手の三手詰を逃して千日手になった。
    private static readonly string[] History = "9g9f 7c7d 9f9e 4c4d 8g8f 5a4b 8f8e 4a5b 7g7f 8b9b 8h4d 4b3b 4d5e 5b6b 5e4d 3b4a 4d5e 4a5a 5e4d 5a4a 4d5e 5c5d 5e4d 7a8b 4d3e 6c6d 3e4d 8b7c 4d3e 1c1d 3e4d 6b6c 4d3e 6a7b 3e4d 9b8b 4d3e 5d5e 3e4d 1d1e 4d5e 6c5c 5e6f 3a3b 7f7e 7b6c 7e7d 7c7d 2h8h 4a5b 6f5e 6c6b 5e6f 2a1c 6f5e P*7f P*7g 7d6e 5e4f 6e5d 7g7f 3c3d 6g6f 2b6f 8h9h 5c4c 9e9d 6b5c 9d9c 3b2a 9c9b 5d6c 9b9a+ 8b6b 9a8a P*7d 9h9a+ 4c5d 9i9b+ 5d6e 9a8b 6e7f 8b8c P*4c 8a9a 2a1b 9a8a 5c5d 8a9a 7f6g 9a8a 6f7e 8a9a 1c2e 9a8a 7e8f P*7g 5d5c P*6h 5c4d 6h6g 5b6a N*7c 6a5b L*5e 5b4a G*5a 4a3a 5e5c+ 6b2b 5c6c 2b3b 4f6d 3a2b 6d8f 2b3c 7c6a+ 1b1c 8f5c+ 4d4e 8a9a 2c2d 8c7d 3c2b 5c4c 2b2a 4c3b 2a3b 7d3d 3b2a 3d4e B*7d 6a6b 2a2b 5a6a 2b3b 6a7a 1c2b 7a8a 3b3c 8a7a 2b1c 7a8a 3c2b 8a7a 2b2a 7a8a 7d8c 8a7a 2a3b 7a8a 3b3a 8a7a 1c1d 7a8a 3a2b 8a7a 2b3a 7a8a 1d2c 8a7a 2c1b 7a8a 8c9d 8a7a 3a2b 9a8a 1b1c 8a9a 2b3a 9a8a 9d8c 8a9a 1c2b 7a8a 2b1c 8a7a 1c2b 7a8a 8c9d 8a7a 2b2c 9a8a 2c1d 8a9a 1d2c 9a8a 3a2a 8a9a 2c1d 9a8a 1d2c 8a9a 2a3a 9a8a 3a3b 8a9a 9d8c 7a8a 3b3a 8a7a 3a3b 7a8a 3b3a 8a7a 3a3b 7a8a 3b2b 8a7a 8c7d 7a8a 2b1b 8a7a 1b2a 7a8a 2c1b 8a7a 1b2c 7a8a 2a3b 8a7a 2c1d 7a8a 3b2b 8a7a 2b3b 7a8a 3b3c 8a7a 3c3b 7a8a 1d2c 8a7a".Split(' ');

    internal static void Run()
    {
        static string Square(string s) => (10 - int.Parse(s[..1])).ToString() + (char)('a' + 'i' - s[1]);
        static string Flip(string m) => (m[1] == '*' ? m[..2] : Square(m[..2])) + Square(m.Substring(2, 2)) + (m.EndsWith("+") ? "+" : "");
        foreach (bool reverse in new[] { false, true })
        {
            Position Root(int count) => Position.FromCommand(((reverse ? "sfen lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL w - 1 moves " : "startpos moves ") + string.Join(' ', History.Take(count).Select(m => reverse ? Flip(m) : m))).Split(' '), true);
            Move? Select(Position p, bool on, int ms = 1000) => p.BestMove(ms,
                immediateMateFirstPass: true, avoidPerpetualCheckLoss: true, scoreQuietFourfoldRepetition: true,
                checkForcedMateInThree: true, checkTwoReplyMateInThree: true, checkThreeReplyMateInThree: true,
                checkMateInThreeWithHistory: true, checkFourReplyMateInThree: on);
            foreach (int n in new[] { 222, 226, 230 })
            {
                var state = Root(n);
                var off = Select(state, false);
                if (off is null || state.LastScore == 99997)
                    throw new InvalidOperationException("four reply default off");
                var on = Select(state, true);
                if (on is null || state.LastScore != 99997 || state.LastDepth != 3)
                    throw new InvalidOperationException("four reply forced mate");
                var next = state.After(on.Value);
                var replies = next.AllLegalMoves().ToArray();
                if (!next.ResearchInCheck || replies.Length != 4 || replies.Any(r => !next.After(r).AllLegalMoves().Any(m => { var x = next.After(r).After(m); return x.ResearchInCheck && !x.AllLegalMoves().Any(); })))
                    throw new InvalidOperationException("four reply proof");
                var fallback = Select(state, true, 0);
                if (fallback is null || !state.AllLegalMoves().Contains(fallback.Value) || state.LastScore == 99997)
                    throw new InvalidOperationException("four reply short budget");
            }
            var negative = Root(150);
            var partial = negative.After(negative.AllLegalMoves().Single(m => m.ToUsi() == (reverse ? Flip("R*5b") : "R*5b")));
            var partialReplies = partial.AllLegalMoves().ToArray();
            if (partialReplies.Length != 4 || partialReplies.Count(r => partial.After(r).AllLegalMoves().Any(m => { var x = partial.After(r).After(m); return x.ResearchInCheck && !x.AllLegalMoves().Any(); })) != 3)
                throw new InvalidOperationException("four reply counterexample fixture");
            Select(negative, true);
            if (negative.LastScore == 99997)
                throw new InvalidOperationException("four reply partial proof false mate");
            var old = Root(232);
            Select(old, false);
            if (old.LastScore != 99997)
                throw new InvalidOperationException("existing three reply mate");
            Select(old, true);
            if (old.LastScore != 99997)
                throw new InvalidOperationException("four reply preserves existing proof");
            var draw = Root(233);
            Select(draw, true);
            if (draw.LastScore != 0)
                throw new InvalidOperationException("quiet repetition retained");
        }
        Console.WriteLine("PASS: four-reply mate, color reversal, partial-proof counterexample, quiet repetition and zero budget");
    }
}
