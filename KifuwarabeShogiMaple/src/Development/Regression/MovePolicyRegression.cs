internal static class MovePolicyRegression
{
    internal static void Run()
    {
        static void Check(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }
        static Position Read(string sfen) => Position.FromCommand(("sfen " + sfen).Split(' '));

        var resign = new ResignPolicy();
        Check(resign.ChooseMove() == "resign", "resignation base");
        foreach (var fixture in new[]
        {
            (Sfen: "k8/9/9/4p4/4G4/9/9/9/8K b - 1", Capture: "5e5d"),
            (Sfen: "k8/9/9/9/4g4/4P4/9/9/8K w - 1", Capture: "5e5f")
        })
        {
            var position = Read(fixture.Sfen);
            string key = position.ResearchKey;
            var legal = position.AllLegalMoves().ToArray();
            var capture = legal.Single(move => move.ToUsi() == fixture.Capture);
            var random = new RandomMovePolicy(position, [capture]);
            Check(random.SelectMove() == capture && ((ResignPolicy)random).ChooseMove() == fixture.Capture, "prepared candidates lost");
            var empty = new RandomMovePolicy(position, []);
            Check(empty.SelectMove() is null && empty.ChooseMove() == "resign", "empty candidates did not use base");
            var material = new MaterialGainPolicy(position);
            Check(material.SelectMove() == capture && ((ResignPolicy)material).ChooseMove() == fixture.Capture, "material/perspective extension");
            var other = legal.First(move => move != capture);
            Check(new MaterialGainPolicy(position, [other]).SelectMove() == other, "material ignored upstream candidates");
            Check(position.ResearchKey == key, "policy modified input position");
        }
        var start = Position.Start();
        var startMoves = start.AllLegalMoves().ToHashSet();
        // 32回は、選んだ手が常に元の合法手に含まれるかを繰り返し確かめる検査回数。
        for (int attempt = 0; attempt < 32; attempt++)
            Check(new RandomMovePolicy(start).SelectMove() is { } selectedMove && startMoves.Contains(selectedMove), "random returned an illegal move");
        var mate = Read("4k4/9/9/9/9/9/4r4/3r1r3/4K4 b - 1");
        Check(new RandomMovePolicy(mate).ChooseMove() == "resign", "random/no legal moves");
        Check(new MaterialGainPolicy(mate).ChooseMove() == "resign", "material/no legal moves");
        Console.WriteLine("PASS: shared resignation/random/material policy chain, prepared candidates, both sides and input preservation");
    }
}
