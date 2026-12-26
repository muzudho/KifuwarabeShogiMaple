internal sealed partial class Position
{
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
