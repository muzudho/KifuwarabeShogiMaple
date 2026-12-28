// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    // 方策が期限を設定しない間は、時間制限を設けない。
    [ThreadStatic]
    private static long? searchDeadline = null;
    private static void CheckSearchTime()
    {
        // 準備済み[Step05-16]：各処理が共有する時計の監視用具。（実装不要）
        if (searchDeadline is long d && System.Diagnostics.Stopwatch.GetTimestamp() >= d)
            throw new TimeoutException("research search budget");
    }
}
