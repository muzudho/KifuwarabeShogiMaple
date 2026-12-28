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
            // TODO[Step09-01]-[00]: ■ 実装：練習用の方策が有効かを調べる。
            // TODO[Step09-01]-[01]: ・ ヒント：各設定はboolまたはCapturePreference。条件を論理和でつなげられる。
            // TODO[Step09-01]-[02]: ・ ヒント：お手本と同じ有効化条件にする。PreferCapturesはOffかどうかを比べる。
            throw new System.NotImplementedException("Step09: Enabled を実装してください。");
        }
    }

    internal static BeginnerMoveOptions All
    {
        get
        {
            // TODO[Step09-02]-[00]: ■ 実装：まとめて使う設定を作る。
            // TODO[Step09-02]-[01]: ・ ヒント：BeginnerMoveOptionsのコンストラクター引数を確認する。
            // TODO[Step09-02]-[02]: ・ ヒント：まとめて使う方策のboolと、駒取りの設定を渡して作る。
            throw new System.NotImplementedException("Step09: All を実装してください。");
        }
    }
}

internal sealed partial class Position
{
    internal bool IsImmediateMate(Move move)
    {
        // TODO[Step09-14]-[00]: ■ 実装：１手で詰む候補かを調べる。
        // TODO[Step09-14]-[01]: ・ ヒント：Applyで１手進めた局面を作る。
        // TODO[Step09-14]-[02]: ・ ヒント：相手玉が王手され、相手のLegalMovesが１つもないかを調べる。
        throw new System.NotImplementedException("Step09: IsImmediateMate を実装してください。");
    }

    internal Move[] PracticeCandidates(Move[] legal, BeginnerMoveOptions options, bool immediateMateFirstPass)
    {
        // TODO[Step09-16]-[00]: ■ 実装：即詰みの確認を先に行うかを含めて方策をまとめる。
        // TODO[Step09-16]-[01]: ・ ヒント：immediateMateFirstPassが有効なら、IsImmediateMateで候補を調べる。
        // TODO[Step09-16]-[02]: ・ ヒント：詰む候補があれば優先し、なければBeginnerCandidatesへ渡す。
        throw new System.NotImplementedException("Step09: PracticeCandidates を実装してください。");
    }

    // Each strategy is optional. Never remove the last legal move.
    internal Move[] BeginnerCandidates(Move[] legal, BeginnerMoveOptions options)
    {
        // TODO[Step09-15]-[00]: ■ 実装：ここまでの判定と設定を組み合わせて候補を絞る。
        // TODO[Step09-15]-[01]: ・ ヒント：各設定を見て、準備済みの判定とPreferを組み合わせる。
        // TODO[Step09-15]-[02]: ・ ヒント：王手を受けている場面や、候補が尽きる場面に注意。お手本の処理の順番も確認する。
        throw new System.NotImplementedException("Step09: BeginnerCandidates を実装してください。");
    }

    // 歩交換により大駒を取られる場合は、他の安全な着手を候補に残す。
    private bool AllowsImmediateMajorCapture(Move move)
    {
        // TODO[Step09-12]-[00]: ■ 実装：１手進めた後に大駒を取られるかを調べる。
        // TODO[Step09-12]-[01]: ・ ヒント：Apply後の盤で、自分の飛・角・龍・馬を探す。
        // TODO[Step09-12]-[02]: ・ ヒント：見つけた大駒を相手がCanCaptureImmediatelyで取れるかを確認する。
        throw new System.NotImplementedException("Step09: AllowsImmediateMajorCapture を実装してください。");
    }

    // 歩を突いた先で相手の歩が取ってきても、安全に取り返せる場合だけ歩交換を許す。
    private bool IsProtectedPawnExchange(Move move)
    {
        // TODO[Step09-13]-[00]: ■ 実装：歩を取られても安全に取り返せる交換かを調べる。
        // TODO[Step09-13]-[01]: ・ ヒント：成らずに歩を空マスへ進める手かを先に調べる。
        // TODO[Step09-13]-[02]: ・ ヒント：相手の歩による取りを列挙し、どの場合も安全に取り返せるかを確認する。
        throw new System.NotImplementedException("Step09: IsProtectedPawnExchange を実装してください。");
    }

    // Compare the pieces as they stand before the exchange, including existing promotions.
    private bool IsLosingCapture(Move move)
    {
        // TODO[Step09-11]-[00]: ■ 実装：取り返されると損になる交換かを調べる。
        // TODO[Step09-11]-[01]: ・ ヒント：取り先が空なら駒取りではない。ExchangePieceRankで取る側と取られる側を比べる。
        // TODO[Step09-11]-[02]: ・ ヒント：高い順位の駒で低い駒を取るとき、Apply後に取り返されるかを確認する。
        throw new System.NotImplementedException("Step09: IsLosingCapture を実装してください。");
    }

    private static int ExchangePieceRank(PieceKind kind)
    {
        // TODO[Step09-03]-[00]: ■ 実装：駒の交換を比べるための順位を決める。
        // TODO[Step09-03]-[01]: ・ ヒント：switch式で、PieceKindごとの交換用の順位を返せる。
        // TODO[Step09-03]-[02]: ・ ヒント：駒得の点数表とは用途が違う。成駒もそれぞれの順位を持つ。
        throw new System.NotImplementedException("Step09: ExchangePieceRank を実装してください。");
    }

    // Compare the two variants of the same move without preferring a different destination.
    private Move[] FilterPromotionChoices(Move[] legal)
    {
        // TODO[Step09-10]-[00]: ■ 実装：同じ移動先で、成る手・成らない手を比べる。
        // TODO[Step09-10]-[01]: ・ ヒント：同じFrom・ToでPromoteだけが違う候補があるかを調べる。
        // TODO[Step09-10]-[02]: ・ ヒント：歩・飛・角などの基本方針と、桂馬の不成りの利きを分けて考える。
        throw new System.NotImplementedException("Step09: FilterPromotionChoices を実装してください。");
    }

    // Preserve a knight's jump when it attacks an enemy piece or covers a square next to the enemy king.
    private bool KnightHasUsefulUnpromotedAttack(Move move)
    {
        // TODO[Step09-09]-[00]: ■ 実装：桂馬を成らずに残す意味があるかを調べる。
        // TODO[Step09-09]-[01]: ・ ヒント：PromoteをfalseにしたMoveで、移動後の局面を作れる。
        // TODO[Step09-09]-[02]: ・ ヒント：桂馬の利きが敵駒や敵玉の周囲に届くかを調べる。
        throw new System.NotImplementedException("Step09: KnightHasUsefulUnpromotedAttack を実装してください。");
    }

    private static Move[] Prefer(Move[] candidates, Func<Move, bool> predicate)
    {
        // TODO[Step09-04]-[00]: ■ 実装：条件に合う候補を優先する。候補を全部なくさない。
        // TODO[Step09-04]-[01]: ・ ヒント：Func<Move, bool>は、各候補を残したいかを調べる関数。
        // TODO[Step09-04]-[02]: ・ ヒント：条件に合う候補が０個なら、元の候補一覧を返して空にしない。
        throw new System.NotImplementedException("Step09: Prefer を実装してください。");
    }

    private bool IsQuietCornerLanceMove(Move move)
    {
        // TODO[Step09-05]-[00]: ■ 実装：取る手ではない端の香車の移動を見分ける。
        // TODO[Step09-05]-[01]: ・ ヒント：手番から香車の初期位置を決め、move.Fromと駒の種類を確認する。
        // TODO[Step09-05]-[02]: ・ ヒント：駒打ちと駒取りは、この静かな香車移動の判定から除く。
        throw new System.NotImplementedException("Step09: IsQuietCornerLanceMove を実装してください。");
    }

    private int CentralPawnsAdvanced()
    {
        // TODO[Step09-06]-[00]: ■ 実装：中央付近の歩が進んだ数を調べる。
        // TODO[Step09-06]-[01]: ・ ヒント：手番ごとの歩の初期位置を考え、中央付近の筋をたどる。
        // TODO[Step09-06]-[02]: ・ ヒント：初期位置に自分の歩が残っていない筋を数える。
        throw new System.NotImplementedException("Step09: CentralPawnsAdvanced を実装してください。");
    }

    private bool IsInitialCentralPawnPush(Move move)
    {
        // TODO[Step09-07]-[00]: ■ 実装：初期位置付近の歩を突く手を見分ける。
        // TODO[Step09-07]-[01]: ・ ヒント：move.Fromが中央付近の歩の初期位置かを確認する。
        // TODO[Step09-07]-[02]: ・ ヒント：駒打ち・駒取りを除外し、その位置の駒が自分の歩かを調べる。
        throw new System.NotImplementedException("Step09: IsInitialCentralPawnPush を実装してください。");
    }

    // Test only legal captures of the destination, including moves that must promote.
    private bool CanCaptureImmediately(int target)
    {
        // TODO[Step09-08]-[00]: ■ 実装：移動先の駒を次の１手で合法に取れるかを調べる。
        // TODO[Step09-08]-[01]: ・ ヒント：調べるtargetの駒と、手番側の各駒のCanReachを確認する。
        // TODO[Step09-08]-[02]: ・ ヒント：必要な成りも考え、Apply後に自分の玉が王手されない取り方だけを認める。
        throw new System.NotImplementedException("Step09: CanCaptureImmediately を実装してください。");
    }
}
