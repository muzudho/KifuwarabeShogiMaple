// Step09: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal enum CapturePreference
{
    Off,
    Any,
    AvoidLosingExchange
}

internal readonly record struct BeginnerMoveOptions(bool KeepCornerLances, bool AdvanceCentralPawns, bool AvoidImmediateCapture, CapturePreference PreferCaptures = CapturePreference.Off, bool PreferPromotions = false, bool PreferProtectedPawnExchange = false)
{
    internal bool Enabled
    {
        get
        {
            // 準備済み[Step09-01]：設定が選ばれているかを確認する共通処理。（実装不要）
            return KeepCornerLances || AdvanceCentralPawns || AvoidImmediateCapture || PreferCaptures != CapturePreference.Off || PreferPromotions;
        }
    }

    internal static BeginnerMoveOptions All
    {
        get
        {
            // 準備済み[Step09-02]：練習用オプションをまとめる既定設定。（実装不要）
            return new(true, true, true, CapturePreference.AvoidLosingExchange, true);
        }
    }
}

internal sealed partial class Position
{
    /// <summary>ほかの好みより詰む手を優先するために、その１手で詰むかを調べます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>その手で王手し、相手に合法な応手がなければtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面は変更しません。
    ///         探索中に期限へ達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    internal bool IsImmediateMate(Move move)
    {
        // TODO[Step09-14]-[00]: ■ 実装：１手で詰む候補かを調べる。
        throw new System.NotImplementedException("Step09: IsImmediateMate を実装してください。");
    }

    /// <summary>次の１手を選ぶ前に、即詰みの確認と練習用の好みを候補へ反映します。</summary>
    /// <param name="legal">現在局面の合法手配列。</param>
    /// <param name="options">練習用の方策設定。</param>
    /// <param name="immediateMateFirstPass">他の好みより先に１手詰めの候補を確かめるならtrue。</param>
    /// <returns>次の１手を選ぶ処理へ渡す、即詰み確認と設定を反映した候補。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面・入力配列は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    internal Move[] PracticeCandidates(Move[] legal, BeginnerMoveOptions options, bool immediateMateFirstPass)
    {
        // TODO[Step09-16]-[00]: ■ 実装：即詰みの確認を先に行うかを含めて方策をまとめる。
        throw new System.NotImplementedException("Step09: PracticeCandidates を実装してください。");
    }

    // Each strategy is optional. Never remove the last legal move.
    /// <summary>次の１手を選ぶ前に、設定された練習用の好みで合法手の候補を絞ります。</summary>
    /// <param name="legal">現在局面の合法手配列。</param>
    /// <param name="options">有効にする練習用の方策設定。各条件は共通資料を参照。</param>
    /// <returns>次の比較や指し手選択へ渡す候補。合法手があるときは、候補を１つ以上残します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面・入力配列は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    internal Move[] BeginnerCandidates(Move[] legal, BeginnerMoveOptions options)
    {
        // TODO[Step09-15]-[00]: ■ 実装：ここまでの判定と設定を組み合わせて候補を絞る。
        throw new System.NotImplementedException("Step09: BeginnerCandidates を実装してください。");
    }

    // 歩交換により大駒を取られる場合は、他の安全な着手を候補に残す。
    /// <summary>歩交換の候補を残すか判断するために、その手の後に大駒を取られないかを調べます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>その手の後に自分の大駒を相手が合法に取れるならtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面は変更しません。
    ///         探索中に期限へ達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool AllowsImmediateMajorCapture(Move move)
    {
        // TODO[Step09-12]-[00]: ■ 実装：１手進めた後に大駒を取られるかを調べる。
        throw new System.NotImplementedException("Step09: AllowsImmediateMajorCapture を実装してください。");
    }

    // 歩を突いた先で相手の歩が取ってきても、安全に取り返せる場合だけ歩交換を許す。
    /// <summary>安全な歩交換を候補に残すために、歩を取られた後の取り返しを調べます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>歩を突いた後、歩で取るすべての応手に安全な取り返しがあればtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面は変更しません。
    ///         探索中に期限へ達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool IsProtectedPawnExchange(Move move)
    {
        // TODO[Step09-13]-[00]: ■ 実装：歩を取られても安全に取り返せる交換かを調べる。
        throw new System.NotImplementedException("Step09: IsProtectedPawnExchange を実装してください。");
    }

    // Compare the pieces as they stand before the exchange, including existing promotions.
    /// <summary>損になる駒取りを避けるために、相手に取り返される交換かを調べます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>相手に取り返されると不利な交換ならtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面は変更しません。
    ///         探索中に期限へ達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool IsLosingCapture(Move move)
    {
        // TODO[Step09-11]-[00]: ■ 実装：取り返されると損になる交換かを調べる。
        throw new System.NotImplementedException("Step09: IsLosingCapture を実装してください。");
    }

    /// <summary>駒を取り合う手の損得を比べるために、交換比較用の順位を返します。</summary>
    /// <param name="kind">成りを含めた駒の種類。</param>
    /// <returns>取り合う駒を比べるための順位。対応しない種類は0。呼び出し側が、駒得の点数とは別の尺度として使います。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private static int ExchangePieceRank(PieceKind kind)
    {
        // TODO[Step09-03]-[00]: ■ 実装：駒の交換を比べるための順位を決める。
        throw new System.NotImplementedException("Step09: ExchangePieceRank を実装してください。");
    }

    // Compare the two variants of the same move without preferring a different destination.
    /// <summary>指す候補を絞るときに、同じ移動先の成り・不成りを比べます。</summary>
    /// <param name="legal">現在局面の合法手配列。</param>
    /// <returns>成り・不成りの好みで絞った合法手。呼び出し側が、残った手にほかの好みも反映します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面・入力配列は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private Move[] FilterPromotionChoices(Move[] legal)
    {
        // TODO[Step09-10]-[00]: ■ 実装：同じ移動先で、成る手・成らない手を比べる。
        throw new System.NotImplementedException("Step09: FilterPromotionChoices を実装してください。");
    }

    // Preserve a knight's jump when it attacks an enemy piece or covers a square next to the enemy king.
    /// <summary>成り・不成りを選ぶために、不成りの桂馬の利きを残す意味があるかを調べます。</summary>
    /// <param name="move">現在の局面で合法な桂馬の指し手。</param>
    /// <returns>桂馬の不成りの利きを残す有用性があればtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面を変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool KnightHasUsefulUnpromotedAttack(Move move)
    {
        // TODO[Step09-09]-[00]: ■ 実装：桂馬を成らずに残す意味があるかを調べる。
        throw new System.NotImplementedException("Step09: KnightHasUsefulUnpromotedAttack を実装してください。");
    }

    /// <summary>指し手の候補を絞る段階で、渡された条件に合う候補を優先します。</summary>
    /// <param name="candidates">比較する合法手の配列。空配列も可。</param>
    /// <param name="predicate">指し手１つを受け取り、優先する手ならtrue、それ以外はfalseを返す判定関数。</param>
    /// <returns>次の比較や指し手選択へ渡す候補。条件に合う手がなければ、元の候補を残します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：入力配列は変更せず、渡された判定関数を呼び出します。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private static Move[] Prefer(Move[] candidates, Func<Move, bool> predicate)
    {
        // TODO[Step09-04]-[00]: ■ 実装：条件に合う候補を優先する。候補を全部なくさない。
        throw new System.NotImplementedException("Step09: Prefer を実装してください。");
    }

    /// <summary>端の香車を動かしすぎない方針で使うために、駒取りでない香車の移動を見分けます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>駒取りではない初期位置の端の香車の移動ならtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面を変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool IsQuietCornerLanceMove(Move move)
    {
        // TODO[Step09-05]-[00]: ■ 実装：取る手ではない端の香車の移動を見分ける。
        throw new System.NotImplementedException("Step09: IsQuietCornerLanceMove を実装してください。");
    }

    /// <summary>序盤に歩を進める方針で使うために、中央付近の歩が初期位置を離れた筋の数を返します。</summary>
    /// <returns>中央７筋で初期位置に自分の歩が残っていない筋の数。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private int CentralPawnsAdvanced()
    {
        // TODO[Step09-06]-[00]: ■ 実装：中央付近の歩が進んだ数を調べる。
        throw new System.NotImplementedException("Step09: CentralPawnsAdvanced を実装してください。");
    }

    /// <summary>序盤に歩を進める方針で使うために、初期位置の中央寄りの歩を突く手を見分けます。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>中央寄りの初期位置の歩を空マスへ進める手ならtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：元の局面を変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool IsInitialCentralPawnPush(Move move)
    {
        // TODO[Step09-07]-[00]: ■ 実装：初期位置付近の歩を突く手を見分ける。
        throw new System.NotImplementedException("Step09: IsInitialCentralPawnPush を実装してください。");
    }

    // Test only legal captures of the destination, including moves that must promote.
    /// <summary>駒をただ取りされる手を避けるために、相手駒を次の１手で取れるかを調べます。</summary>
    /// <param name="target">対象マスの格納位置0～80。空マス・自駒・玉ではfalse。</param>
    /// <returns>手番側が対象の相手駒を次の１手で合法に取れればtrue。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：局面は変更しません。
    ///         期限に達するとTimeoutException。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「練習用の候補選択」。
    ///     </pre>
    /// </remarks>
    private bool CanCaptureImmediately(int target)
    {
        // TODO[Step09-08]-[00]: ■ 実装：移動先の駒を次の１手で合法に取れるかを調べる。
        throw new System.NotImplementedException("Step09: CanCaptureImmediately を実装してください。");
    }
}
