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
            throw new System.NotImplementedException("Step09: Enabled を実装してください。");
        }
    }

    internal static BeginnerMoveOptions All
    {
        get
        {
            // TODO[Step09-02]-[00]: ■ 実装：まとめて使う設定を作る。
            throw new System.NotImplementedException("Step09: All を実装してください。");
        }
    }
}

internal sealed partial class Position
{
    internal bool IsImmediateMate(Move move)
    {
        // TODO[Step09-14]-[00]: ■ 実装：１手で詰む候補かを調べる。
        throw new System.NotImplementedException("Step09: IsImmediateMate を実装してください。");
    }

    internal Move[] PracticeCandidates(Move[] legal, BeginnerMoveOptions options, bool immediateMateFirstPass)
    {
        // TODO[Step09-16]-[00]: ■ 実装：即詰みの確認を先に行うかを含めて方策をまとめる。
        throw new System.NotImplementedException("Step09: PracticeCandidates を実装してください。");
    }

    // Each strategy is optional. Never remove the last legal move.
    internal Move[] BeginnerCandidates(Move[] legal, BeginnerMoveOptions options)
    {
        // TODO[Step09-15]-[00]: ■ 実装：ここまでの判定と設定を組み合わせて候補を絞る。
        throw new System.NotImplementedException("Step09: BeginnerCandidates を実装してください。");
    }

    // 歩交換により大駒を取られる場合は、他の安全な着手を候補に残す。
    private bool AllowsImmediateMajorCapture(Move move)
    {
        // TODO[Step09-12]-[00]: ■ 実装：１手進めた後に大駒を取られるかを調べる。
        throw new System.NotImplementedException("Step09: AllowsImmediateMajorCapture を実装してください。");
    }

    // 歩を突いた先で相手の歩が取ってきても、安全に取り返せる場合だけ歩交換を許す。
    private bool IsProtectedPawnExchange(Move move)
    {
        // TODO[Step09-13]-[00]: ■ 実装：歩を取られても安全に取り返せる交換かを調べる。
        throw new System.NotImplementedException("Step09: IsProtectedPawnExchange を実装してください。");
    }

    // Compare the pieces as they stand before the exchange, including existing promotions.
    private bool IsLosingCapture(Move move)
    {
        // TODO[Step09-11]-[00]: ■ 実装：取り返されると損になる交換かを調べる。
        throw new System.NotImplementedException("Step09: IsLosingCapture を実装してください。");
    }

    private static int ExchangePieceRank(PieceKind kind)
    {
        // TODO[Step09-03]-[00]: ■ 実装：駒の交換を比べるための順位を決める。
        throw new System.NotImplementedException("Step09: ExchangePieceRank を実装してください。");
    }

    // Compare the two variants of the same move without preferring a different destination.
    private Move[] FilterPromotionChoices(Move[] legal)
    {
        // TODO[Step09-10]-[00]: ■ 実装：同じ移動先で、成る手・成らない手を比べる。
        throw new System.NotImplementedException("Step09: FilterPromotionChoices を実装してください。");
    }

    // Preserve a knight's jump when it attacks an enemy piece or covers a square next to the enemy king.
    private bool KnightHasUsefulUnpromotedAttack(Move move)
    {
        // TODO[Step09-09]-[00]: ■ 実装：桂馬を成らずに残す意味があるかを調べる。
        throw new System.NotImplementedException("Step09: KnightHasUsefulUnpromotedAttack を実装してください。");
    }

    private static Move[] Prefer(Move[] candidates, Func<Move, bool> predicate)
    {
        // TODO[Step09-04]-[00]: ■ 実装：条件に合う候補を優先する。候補を全部なくさない。
        throw new System.NotImplementedException("Step09: Prefer を実装してください。");
    }

    private bool IsQuietCornerLanceMove(Move move)
    {
        // TODO[Step09-05]-[00]: ■ 実装：取る手ではない端の香車の移動を見分ける。
        throw new System.NotImplementedException("Step09: IsQuietCornerLanceMove を実装してください。");
    }

    private int CentralPawnsAdvanced()
    {
        // TODO[Step09-06]-[00]: ■ 実装：中央付近の歩が進んだ数を調べる。
        throw new System.NotImplementedException("Step09: CentralPawnsAdvanced を実装してください。");
    }

    private bool IsInitialCentralPawnPush(Move move)
    {
        // TODO[Step09-07]-[00]: ■ 実装：初期位置付近の歩を突く手を見分ける。
        throw new System.NotImplementedException("Step09: IsInitialCentralPawnPush を実装してください。");
    }

    // Test only legal captures of the destination, including moves that must promote.
    private bool CanCaptureImmediately(int target)
    {
        // TODO[Step09-08]-[00]: ■ 実装：移動先の駒を次の１手で合法に取れるかを調べる。
        throw new System.NotImplementedException("Step09: CanCaptureImmediately を実装してください。");
    }
}
