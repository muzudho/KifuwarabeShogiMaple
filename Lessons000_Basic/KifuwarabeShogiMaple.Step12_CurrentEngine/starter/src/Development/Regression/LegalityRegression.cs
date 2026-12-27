internal static class LegalityRegression
{
    public static void Run()
    {
        int count = 0;
        void Verify(string sfen, string[] moves, bool expected)
        {
            bool legal = true;
            try
            {
                Position.FromCommand(("sfen " + sfen + " moves " + string.Join(" ", moves)).Split(' '));
            }
            catch (FormatException) { legal = false; }
            if (legal != expected)
                throw new Exception("legality mismatch: " + string.Join(" ", moves));
            count++;
        }
        Verify("k8/4P4/9/9/9/9/9/9/4K4 b - 1", new[] { "5b5a+" }, true);
        Verify("k8/4P4/9/9/9/9/9/9/4K4 b - 1", new[] { "5b5a" }, false);
        Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1", new[] { "P*5d" }, false);
        Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1", new[] { "P*4d" }, true);
        Verify("k8/9/9/9/4P4/9/9/9/4K4 b P 1", new[] { "P*4a" }, false);
        Verify("k3r4/9/9/9/9/9/9/4G4/4K4 b - 1", new[] { "5h4h" }, false);
        Verify("k3r4/9/9/9/9/9/9/4G4/4K4 b - 1", new[] { "5h5g" }, true);
        Verify("k3r4/9/9/9/9/9/9/9/4K4 b - 1", new[] { "5i5h" }, false);
        Verify("k3r4/9/9/9/9/9/9/9/4K4 b - 1", new[] { "5i4i" }, true);
        Verify("k8/9/4p4/4R4/9/9/9/9/4K4 b - 1", new[] { "5d5c", "9a8a", "P*4d" }, true);
        Console.WriteLine("PASS: " + count + " promotion/drop/nifu/king-safety/captured-hand checks");
    }
}
