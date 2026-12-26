internal static class BeginnerPawnExchangeRegression
{
    internal static void Run()
    {
        var options = new BeginnerMoveOptions(true, true, true, CapturePreference.Any);
        var enabled = options with
        {
            PreferProtectedPawnExchange = true
        };
        static string[] Candidates(Position position, BeginnerMoveOptions settings)
            => position.PracticeCandidates(position.AllLegalMoves().ToArray(), settings, false)
                .Select(move => move.ToUsi()).Order().ToArray();
        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException(message);
            Console.WriteLine("PASS: " + message);
        }

        var first = Position.FromCommand("sfen 1n1gkgsnl/lrs4b1/ppppppppp/9/1P1GP2P1/P1PP1PP1P/N1SK4N/1BR1G4/L5S1L b - 101".Split(' '));
        Require(!Candidates(first, options).Contains("5e5d"), "protected pawn exchange default remains off");
        Require(Candidates(first, enabled).SequenceEqual(new[] { "5e5d" }), "protected pawn exchange chooses the supported pawn");
        var last = Position.FromCommand("sfen 1n1gkgsnl/lrs4b1/ppppppppp/9/PPPGPPPPP/1S1PG2B1/N7N/2K1R3S/L7L b - 513".Split(' '));
        Require(Candidates(last, enabled).SequenceEqual(new[] { "5e5d", "7e7d" }), "both protected exchanges and no unprotected pawn push");
        var capture = Position.FromCommand("sfen 1n1gkgsnl/lrs4b1/ppppppppp/9/PPP2SPNP/2G1PPGP1/B1NP2K2/3S4R/L7L b - 101".Split(' '));
        Require(Candidates(capture, options).SequenceEqual(Candidates(capture, enabled)), "existing capture priority is preserved");
        const string dragonThreat = "9g9f 9a9b 9f9e 7a7b 8g8f 6a7a 8f8e 7a6a 7g7f 6a7a 7f7e 7a6a 6g6f 6a7a 6f6e 7a6a 5g5f 6a7a 5f5e 7a6a 4g4f 6a7a 4f4e 7a6a 3g3f 6a7a 3f3e 7a6a 2g2f 6a7a 2f2e 7a6a 2e2d 2c2d 2h2d 6a7a 2d2c+ 7a6a 3e3d 3c3d 2c4c P*4b 4c5c P*5b";
        static string FlipSquare(string square) =>
            $"{10 - int.Parse(square[..1])}{(char)('a' + 'i' - square[1])}";
        static string FlipMove(string move) =>
            (move[1] == '*' ? move[..2] : FlipSquare(move[..2]))
            + FlipSquare(move.Substring(2, 2)) + (move.EndsWith('+') ? "+" : "");
        foreach (bool reverse in new[] { false, true })
        {
            var history = dragonThreat.Split(' ').Select(move => reverse ? FlipMove(move) : move);
            var prefix = reverse
                ? "sfen lnsgkgsnl/1r5b1/ppppppppp/9/9/9/PPPPPPPPP/1B5R1/LNSGKGSNL w - 1 moves "
                : "startpos moves ";
            var board = Position.FromCommand((prefix + string.Join(' ', history)).Split(' '), true);
            var guarded = new BeginnerMoveOptions(false, false, true, CapturePreference.AvoidLosingExchange,
                PreferProtectedPawnExchange: true);
            var pawnPush = reverse ? FlipMove("6e6d") : "6e6d";
            Require(!Candidates(board, guarded).Contains(pawnPush), "pawn exchange must not leave a dragon to be captured");
            var best = board.BestMove(1000, scoreQuietFourfoldRepetition: true, beginner: guarded);
            var dragonSquare = reverse ? FlipSquare("5c") : "5c";
            Require(best is Move retreat && retreat.ToUsi().StartsWith(dragonSquare)
                && !board.After(retreat).AllLegalMoves().Any(reply => reply.To == retreat.To),
                "threatened dragon can retreat safely before exchanging pawns");
        }
        var alone = new BeginnerMoveOptions(false, false, false, PreferProtectedPawnExchange: true);
        Require(!alone.Enabled && Candidates(last, alone).SequenceEqual(last.AllLegalMoves().Select(x => x.ToUsi()).Order()), "pawn exchange requires avoid immediate capture");
    }
}

