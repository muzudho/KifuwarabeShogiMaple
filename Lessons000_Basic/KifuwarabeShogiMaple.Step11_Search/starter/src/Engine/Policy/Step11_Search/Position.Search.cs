// Step11: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public int LastScore { get; private set; }
    public long LastNodes { get; private set; }
    public int LastDepth { get; private set; }
    public bool LastTimedOut { get; private set; }

    /// <summary>探索候補から連続王手の反則を避けるために、反則につながる指し手を調べます。</summary>
    /// <returns>反則につながる指し手の集合。呼び出し側が探索候補から除くときに使います。履歴がなければ空です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：局面・履歴は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「探索と反則回避」。
    ///     </pre>
    /// </remarks>
    internal IReadOnlySet<Move> PerpetualCheckLossMoves()
    {
        // TODO[Step11-01]-[00]: ■ 実装：履歴を使い、連続王手の反則につながる候補を調べる。
        throw new System.NotImplementedException("Step11: PerpetualCheckLossMoves を実装してください。");
    }

    /// <summary>探索を始めるときに、反則回避の設定に従って最初の候補を返します。</summary>
    /// <param name="avoidPerpetualCheckLoss">連続王手の反則になる候補を避けるならtrue。</param>
    /// <returns>これから探索する最初の合法手候補。反則回避で候補をすべてなくすことはしません。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：局面・履歴は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「探索と反則回避」。
    ///     </pre>
    /// </remarks>
    internal IEnumerable<Move> RootMoves(bool avoidPerpetualCheckLoss)
    {
        // TODO[Step11-02]-[00]: ■ 実装：反則を避ける設定に応じ、探索する最初の候補を決める。
        throw new System.NotImplementedException("Step11: RootMoves を実装してください。");
    }

    /// <summary>通信側へ次の１手を返すために、持ち時間の範囲で候補とその先の局面を比べます。</summary>
    /// <param name="milliseconds">探索に使う時間の上限（ミリ秒）。0～1000。範囲外は例外。</param>
    /// <param name="immediateMateFirstPass">１手詰めの候補を先に確かめるか。</param>
    /// <param name="avoidImmediateMateOnTimeout">時間切れ時の即詰み回避を使うか。</param>
    /// <param name="avoidPerpetualCheckLoss">連続王手の反則回避を使うか。</param>
    /// <param name="scoreQuietFourfoldRepetition">静かな手による千日手を評価へ反映するか。</param>
    /// <param name="reviewBishopExchange">角交換の比較を追加するか。</param>
    /// <param name="checkForcedMateInThree">応手が強制される三手詰めの確認を使うか。</param>
    /// <param name="checkTwoReplyMateInThree">２応手の三手詰め確認を使うか。</param>
    /// <param name="beginner">練習用の候補選択設定。</param>
    /// <param name="checkThreeReplyMateInThree">３応手の三手詰め確認を使うか。</param>
    /// <param name="checkMateInThreeWithHistory">履歴を考慮した三手詰め確認を使うか。</param>
    /// <param name="checkFourReplyMateInThree">４応手の三手詰め確認を使うか。</param>
    /// <param name="scoreNonPerpetualFourfoldRepetition">連続王手以外の千日手を評価へ反映するか。</param>
    /// <returns>通信側へ渡すために選んだ合法手。合法手がなければnullで、通信側が投了の応答にします。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：LastScore・LastNodes・LastDepth・LastTimedOutを更新し、呼び出し側が思考結果を確認できるようにします。
    ///         元の盤・持ち駒は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「探索と反則回避」。
    ///     </pre>
    /// </remarks>
    public Move? BestMove(int milliseconds = 200, bool immediateMateFirstPass = false, bool avoidImmediateMateOnTimeout = false, bool avoidPerpetualCheckLoss = false, bool scoreQuietFourfoldRepetition = false, bool reviewBishopExchange = false, bool checkForcedMateInThree = false, bool checkTwoReplyMateInThree = false, BeginnerMoveOptions beginner = default, bool checkThreeReplyMateInThree = false, bool checkMateInThreeWithHistory = false, bool checkFourReplyMateInThree = false, bool scoreNonPerpetualFourfoldRepetition = false)
    {
        // TODO[Step11-04]-[00]: ■ 実装：時間管理・評価・履歴・候補の比較をまとめ、指し手を選ぶ。長いのでお手本のまとまりごとに進める。
        throw new System.NotImplementedException("Step11: BestMove を実装してください。");
    }

    /// <summary>現在の候補を角交換の候補と比べ直し、改善する手が見つかれば返します。</summary>
    /// <param name="baseline">現在採用している合法手。</param>
    /// <param name="roots">比較対象となる最初の合法手候補。</param>
    /// <returns>改善した指し手と点数。呼び出し側が現在の採用手と置き換えます。対象外・改善なしならnullで、元の採用手を残します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：探索した節点をLastNodesへ加算します。
    ///         元の局面・候補は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「探索と反則回避」。
    ///     </pre>
    /// </remarks>
    private (Move Move, int Score)? ReviewBishopExchange(Move baseline, List<Move> roots)
    {
        // TODO[Step11-03]-[00]: ■ 実装：角交換と取り返しまで比べ直す処理を用意する。
        throw new System.NotImplementedException("Step11: ReviewBishopExchange を実装してください。");
    }
}
