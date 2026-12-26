internal static class ThinkBudgetRegression
{
    public static void Run()
    {
        foreach (int limit in new[] { 0, 1, 200 })
        {
            var b = Position.Start();
            var timer = System.Diagnostics.Stopwatch.StartNew();
            var m = b.BestMove(limit);
            timer.Stop();
            if (m is null)
                throw new Exception("fallback missing");
            Position.FromCommand(new[] { "startpos", "moves", m.Value.ToUsi() });
            if (limit == 0 && (!b.LastTimedOut || b.LastDepth != 0))
                throw new Exception("zero budget fallback");
            if (timer.ElapsedMilliseconds > 1000)
                throw new Exception("budget overrun");
            Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new
            {
                Limit = limit,
                Move = m.Value.ToUsi(),
                b.LastDepth,
                b.LastTimedOut,
                Ms = timer.ElapsedMilliseconds
            }));
        }
    }
}
