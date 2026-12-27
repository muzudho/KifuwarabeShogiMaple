// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    // 方策が期限を設定しない間は、時間制限を設けない。
    [ThreadStatic]
    private static long? searchDeadline = null;
    private static void CheckSearchTime()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: CheckSearchTime を実装してください。");
    }
}
