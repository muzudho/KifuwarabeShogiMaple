// Step11: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public int LastScore { get; private set; }
    public long LastNodes { get; private set; }
    public int LastDepth { get; private set; }
    public bool LastTimedOut { get; private set; }

    internal IReadOnlySet<Move> PerpetualCheckLossMoves()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step11: PerpetualCheckLossMoves を実装してください。");
    }

    internal IEnumerable<Move> RootMoves(bool avoidPerpetualCheckLoss)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step11: RootMoves を実装してください。");
    }

    public Move? BestMove(int milliseconds = 200, bool immediateMateFirstPass = false, bool avoidImmediateMateOnTimeout = false, bool avoidPerpetualCheckLoss = false, bool scoreQuietFourfoldRepetition = false, bool reviewBishopExchange = false, bool checkForcedMateInThree = false, bool checkTwoReplyMateInThree = false, BeginnerMoveOptions beginner = default, bool checkThreeReplyMateInThree = false, bool checkMateInThreeWithHistory = false, bool checkFourReplyMateInThree = false, bool scoreNonPerpetualFourfoldRepetition = false)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step11: BestMove を実装してください。");
    }

    private (Move Move, int Score)? ReviewBishopExchange(Move baseline, List<Move> roots)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step11: ReviewBishopExchange を実装してください。");
    }
}
