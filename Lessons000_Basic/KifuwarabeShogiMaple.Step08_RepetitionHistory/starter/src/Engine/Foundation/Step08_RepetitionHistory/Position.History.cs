// Step08: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    /// <summary>次の指し手で千日手や連続王手を調べられるように、指定局面と、必要なら途中の履歴を作ります。</summary>
    /// <param name="words">
    ///     <pre>
    ///         positionの先頭語を除いた配列。
    ///
    ///         例：["startpos", "moves", "7g7f"]。
    ///     </pre>
    /// </param>
    /// <param name="trackRepetitions">初期局面と各着手後の履歴を記録するならtrue。</param>
    /// <returns>次の思考で使う現在局面。履歴を記録した場合は、呼び出し側が千日手や連続王手の判定に使えます。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい局面と必要な履歴を作ります。
    ///         入力配列は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「局面キーと履歴」。
    ///     </pre>
    /// </remarks>
    public static Position FromCommand(string[] words, bool trackRepetitions)
    {
        // TODO[Step08-04]-[00]: ■ 実装：指し手列を進めながら、局面と王手の履歴を記録する。
        throw new System.NotImplementedException("Step08: FromCommand を実装してください。");
    }

    /// <summary>千日手の判定で同じ局面を数えられるように、比較用の文字列を返します。</summary>
    /// <value>同じ配置・持ち駒・手番なら同じになる比較用の文字列。呼び出し側が、この文字列ごとの出現回数を数えます。手数は含めません。</value>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「局面キーと履歴」。
    ///     </pre>
    /// </remarks>
    internal string ResearchKey
    {
        get
        {
            // TODO[Step08-01]-[00]: ■ 実装：盤・持ち駒・手番を比較用の文字列にする。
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
            // 準備済み[Step08-02]：履歴を読み取り専用で公開するアクセサー。（実装不要）
            return repetitionHistory is null ? Array.Empty<RepetitionEntry>() : repetitionHistory.AsReadOnly();
        }
    }

    // 次の局面を追加した時点で同一局面が４回にならないことを確かめる。
    /// <summary>探索で次の局面へ進めるかを判断するために、同一局面の４回目にならないかを返します。</summary>
    /// <param name="history">これまでの局面キー別の出現回数。</param>
    /// <param name="key">次に追加する局面のキー。</param>
    /// <param name="attackKey">途中に追加する攻め側の局面キー。なければnull。</param>
    /// <param name="replyKey">途中に追加する応手後の局面キー。なければnull。</param>
    /// <returns>
    ///     <pre>
    ///         次の局面を加えても同一局面の４回目に達しなければtrue、４回目以降になるならfalse。
    ///         呼び出し側が、探索でその手を先へ進めるか判断します。
    ///     </pre>
    /// </returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「局面キーと履歴」。
    ///     </pre>
    /// </remarks>
    internal static bool IsBeforeFourfold(IReadOnlyDictionary<string, int> history, string key, string? attackKey = null, string? replyKey = null)
    {
        // TODO[Step08-03]-[00]: ■ 実装：同じ局面が４回目にならないかを確認する。
        throw new System.NotImplementedException("Step08: IsBeforeFourfold を実装してください。");
    }
}
