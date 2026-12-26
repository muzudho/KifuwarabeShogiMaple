internal sealed partial class Position
{
    private int GamePly
    {
        get; set;
    }

    internal bool ResearchInCheck => InCheck(black);
    internal string ResearchKey => (black ? "b:" : "w:") +
        string.Join(',', board.Select(p => (p.Black ? 1 : -1) * (int)p.Kind)) + ":" +
        string.Join(',', hands.Cast<int>());
    // USIで渡された局面履歴を保持する。着手候補から外す判断は Policy 側で行う。
    private sealed record RepetitionEntry(string Key, bool? MoverBlack, bool Check);
    private List<RepetitionEntry>? repetitionHistory;

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    internal static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key,
        string? attackKey = null, string? replyKey = null) =>
        history.GetValueOrDefault(key) + (key == attackKey ? 1 : 0) + (key == replyKey ? 1 : 0) < 3;
}
