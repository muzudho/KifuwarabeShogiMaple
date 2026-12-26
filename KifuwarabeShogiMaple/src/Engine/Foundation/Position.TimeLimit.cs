internal sealed partial class Position
{
    // 方策が期限を設定しない間は、時間制限を設けない。
    [ThreadStatic] private static long? searchDeadline = null;
    private static void CheckSearchTime()
    {
        if (searchDeadline is long d && System.Diagnostics.Stopwatch.GetTimestamp() >= d)
            throw new TimeoutException("research search budget");
    }
}
