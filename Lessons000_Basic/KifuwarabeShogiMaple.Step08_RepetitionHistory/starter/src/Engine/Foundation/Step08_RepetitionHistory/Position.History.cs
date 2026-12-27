// Step08: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public static Position FromCommand(string[] words, bool trackRepetitions)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step08: FromCommand を実装してください。");
    }

    internal string ResearchKey
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step08: ResearchKey を実装してください。");
        }
    }

    // USIで渡された局面履歴を保持する。着手候補から外す判断は Policy 側で行う。
    internal sealed record RepetitionEntry(string Key, bool? MoverBlack, bool Check);
    private List<RepetitionEntry>? repetitionHistory;
    internal IReadOnlyList<RepetitionEntry> RepetitionHistory
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step08: RepetitionHistory を実装してください。");
        }
    }

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    internal static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key, string? attackKey = null, string? replyKey = null)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step08: IsBeforeFourfold を実装してください。");
    }
}
