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
        throw new System.NotImplementedException("Step11: PerpetualCheckLossMoves を実装してください。");
    }

    internal IEnumerable<Move> RootMoves(bool avoidPerpetualCheckLoss)
    {
        // TODO[Step11-02]-[00]: ■ 実装：反則を避ける設定に応じ、探索する最初の候補を決める。
        throw new System.NotImplementedException("Step11: RootMoves を実装してください。");
    }

    public Move? BestMove(int milliseconds = 200, bool immediateMateFirstPass = false, bool avoidImmediateMateOnTimeout = false, bool avoidPerpetualCheckLoss = false, bool scoreQuietFourfoldRepetition = false, bool reviewBishopExchange = false, bool checkForcedMateInThree = false, bool checkTwoReplyMateInThree = false, BeginnerMoveOptions beginner = default, bool checkThreeReplyMateInThree = false, bool checkMateInThreeWithHistory = false, bool checkFourReplyMateInThree = false, bool scoreNonPerpetualFourfoldRepetition = false)
    {
        // TODO[Step11-04]-[00]: ■ 実装：時間管理・評価・履歴・候補の比較をまとめ、指し手を選ぶ。長いのでお手本のまとまりごとに進める。
        throw new System.NotImplementedException("Step11: BestMove を実装してください。");
    }

    private (Move Move, int Score)? ReviewBishopExchange(Move baseline, List<Move> roots)
    {
        // TODO[Step11-03]-[00]: ■ 実装：角交換と取り返しまで比べ直す処理を用意する。
        throw new System.NotImplementedException("Step11: ReviewBishopExchange を実装してください。");
    }
}
