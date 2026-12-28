// Step11: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public int LastScore { get; private set; }
    public long LastNodes { get; private set; }
    public int LastDepth { get; private set; }
    public bool LastTimedOut { get; private set; }

    internal IReadOnlySet<Move> PerpetualCheckLossMoves()
    {
        // TODO[Step11-01]-[00]: ■ 実装：履歴を使い、連続王手の反則につながる候補を調べる。
        // TODO[Step11-01]-[01]: ・ ヒント：repetitionHistoryがなければ空の集合を返せる。
        // TODO[Step11-01]-[02]: ・ ヒント：王手を続けた区間のキーの重複と、候補・相手の応手の後のキーを比べる。
        throw new System.NotImplementedException("Step11: PerpetualCheckLossMoves を実装してください。");
    }

    internal IEnumerable<Move> RootMoves(bool avoidPerpetualCheckLoss)
    {
        // TODO[Step11-02]-[00]: ■ 実装：反則を避ける設定に応じ、探索する最初の候補を決める。
        // TODO[Step11-02]-[01]: ・ ヒント：設定が無効ならLegalMovesをそのまま使う。
        // TODO[Step11-02]-[02]: ・ ヒント：PerpetualCheckLossMovesを除いて候補が残れば使い、全部なくなるなら元の候補を残す。
        throw new System.NotImplementedException("Step11: RootMoves を実装してください。");
    }

    public Move? BestMove(int milliseconds = 200, bool immediateMateFirstPass = false, bool avoidImmediateMateOnTimeout = false, bool avoidPerpetualCheckLoss = false, bool scoreQuietFourfoldRepetition = false, bool reviewBishopExchange = false, bool checkForcedMateInThree = false, bool checkTwoReplyMateInThree = false, BeginnerMoveOptions beginner = default, bool checkThreeReplyMateInThree = false, bool checkMateInThreeWithHistory = false, bool checkFourReplyMateInThree = false, bool scoreNonPerpetualFourfoldRepetition = false)
    {
        // TODO[Step11-04]-[00]: ■ 実装：時間管理・評価・履歴・候補の比較をまとめ、指し手を選ぶ。長いのでお手本のまとまりごとに進める。
        // TODO[Step11-04]-[01]: ・ ヒント：最初に合法な退避手を確保し、LastScore・LastNodes・LastDepthなどを初期化する。
        // TODO[Step11-04]-[02]: ・ ヒント：１手読み・応手の比較・詰みの確認をまとまりごとに進める。時間切れでも読み終えた結果だけを採用する。
        throw new System.NotImplementedException("Step11: BestMove を実装してください。");
    }

    private (Move Move, int Score)? ReviewBishopExchange(Move baseline, List<Move> roots)
    {
        // TODO[Step11-03]-[00]: ■ 実装：角交換と取り返しまで比べ直す処理を用意する。
        // TODO[Step11-03]-[01]: ・ ヒント：角道に歩を差し出す候補かを確認し、角交換と取り返しが成立する候補を探す。
        // TODO[Step11-03]-[02]: ・ ヒント：同じ深さと評価条件で元の候補と比較し、CheckSearchTimeを呼んで時間内に収める。
        throw new System.NotImplementedException("Step11: ReviewBishopExchange を実装してください。");
    }
}
