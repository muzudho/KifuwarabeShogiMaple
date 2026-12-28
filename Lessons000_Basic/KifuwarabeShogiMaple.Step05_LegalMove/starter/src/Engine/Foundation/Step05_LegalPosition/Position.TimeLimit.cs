// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    // 方策が期限を設定しない間は、時間制限を設けない。
    [ThreadStatic]
    private static long? searchDeadline = null;
    private static void CheckSearchTime()
    {
        // TODO[Step05-16]-[00]: ■ 実装：期限が設定されている場合の時間切れを確認する。
        throw new System.NotImplementedException("Step05: CheckSearchTime を実装してください。");
    }
}
