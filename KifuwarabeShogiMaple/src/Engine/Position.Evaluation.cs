// NODE[10]: 駒の価値と、指定した側から見た駒得
internal sealed partial class Position
{
    private static readonly int[] PieceValues = [0, 100, 300, 320, 450, 550, 800, 1000, 0, 550, 550, 550, 550, 1000, 1200];
    internal int ResearchEvaluation => Material(black);
    // 子局面を評価せず、手の捕獲・成り情報だけで順序を決める。
    internal int ResearchOrderScore(Move move) => PieceValues[(int)board[move.To].Kind] * 2 +
        (move.Promote ? PieceValues[(int)Promoted(board[move.From].Kind)] - PieceValues[(int)board[move.From].Kind] : 0);
    private int Material(bool own)
    {
        var score = 0;
        foreach (var piece in board)
            score += PieceValues[(int)piece.Kind] * (piece.Black == own ? 1 : -1);
        for (var kind = PieceKind.Pawn; kind <= PieceKind.Rook; kind++)
            score += (hands[Side(own), (int)kind] - hands[Side(!own), (int)kind]) * PieceValues[(int)kind];
        return score;
    }

    // NODE[11]: 指し手から学習用の特徴を取り出す
    public static AvoidPolicy? Policy
    {
        get; set;
    }
    public string[] PolicyFeatures(Move move)
    {
        int Orient(int square) => black ? square : 80 - square;
        var piece = move.Drop != PieceKind.Empty ? move.Drop : board[move.From].Kind;
        return ["piece:"+piece, "to:"+piece+":"+Orient(move.To),
            "from:"+piece+":"+(move.From < 0 ? -1 : Orient(move.From)),
            "capture:"+board[move.To].Kind, "promote:"+move.Promote,
            "drop:"+(move.Drop != PieceKind.Empty), "check:"+Apply(move).InCheck(!black)];
    }
}
