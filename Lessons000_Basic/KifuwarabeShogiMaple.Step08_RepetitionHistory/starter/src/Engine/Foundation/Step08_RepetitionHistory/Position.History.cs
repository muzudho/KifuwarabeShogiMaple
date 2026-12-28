// Step08: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public static Position FromCommand(string[] words, bool trackRepetitions)
    {
        // TODO[Step08-04]-[00]: ■ 実装：指し手列を進めながら、局面と王手の履歴を記録する。
        // TODO[Step08-04]-[01]: ・ ヒント：trackRepetitionsがfalseなら、前段階のFromCommand(words)を使える。
        // TODO[Step08-04]-[02]: ・ ヒント：初期局面を履歴に入れ、各手の後にキー・指した側・王手かどうかをRepetitionEntryへ記録する。
        throw new System.NotImplementedException("Step08: FromCommand を実装してください。");
    }

    internal string ResearchKey
    {
        get
        {
            // TODO[Step08-01]-[00]: ■ 実装：盤・持ち駒・手番を比較用の文字列にする。
            // TODO[Step08-01]-[01]: ・ ヒント：boardの駒の種類・色、hands、blackを文字列にまとめられる。
            // TODO[Step08-01]-[02]: ・ ヒント：同じ駒配置でも手番や持ち駒が違えば、別のキーになるようにする。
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
            // TODO[Step08-02]-[00]: ■ 実装：保持した履歴を読み取り用に返す。
            // TODO[Step08-02]-[01]: ・ ヒント：repetitionHistoryは、まだ記録されていないとnullの場合がある。
            // TODO[Step08-02]-[02]: ・ ヒント：未記録なら空の一覧、記録済みならAsReadOnly()で読み取り用に返せる。
            throw new System.NotImplementedException("Step08: RepetitionHistory を実装してください。");
        }
    }

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    internal static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key, string? attackKey = null, string? replyKey = null)
    {
        // TODO[Step08-03]-[00]: ■ 実装：同じ局面が４回目にならないかを確認する。
        // TODO[Step08-03]-[01]: ・ ヒント：辞書のGetValueOrDefaultで、それまでの出現回数を読める。
        // TODO[Step08-03]-[02]: ・ ヒント：途中のattackKey・replyKeyも加味して、次の追加が４回目にならないかを比べる。
        throw new System.NotImplementedException("Step08: IsBeforeFourfold を実装してください。");
    }
}
