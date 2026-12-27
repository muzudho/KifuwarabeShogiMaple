// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private IEnumerable<Move> LegalMoves(bool allowDrops = true)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: LegalMoves を実装してください。");
    }

    private bool PawnInFile(int file)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: PawnInFile を実装してください。");
    }

    private Position Apply(Move move)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Apply を実装してください。");
    }

    private bool InCheck(bool side)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: InCheck を実装してください。");
    }

    private bool CanReach(Piece piece, int from, int to)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: CanReach を実装してください。");
    }

    private bool PathClear(int from, int to, int dx, int dy)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: PathClear を実装してください。");
    }

    private int FarRank(int square)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: FarRank を実装してください。");
    }

    private static int Side(bool black)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Side を実装してください。");
    }

    private static bool DeadRank(PieceKind kind, int distance)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: DeadRank を実装してください。");
    }

    private static PieceKind ReadPiece(char symbol)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: ReadPiece を実装してください。");
    }

    private static PieceKind Promoted(PieceKind kind)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Promoted を実装してください。");
    }

    private static PieceKind Unpromoted(PieceKind kind)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Unpromoted を実装してください。");
    }
}
