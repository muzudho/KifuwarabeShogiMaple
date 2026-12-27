// Step05: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
using System.Globalization;

internal sealed partial class Position
{
    internal const string Symbols = " PLNSGBRK";
    private readonly Piece[] board;
    private readonly int[, ] hands;
    private readonly bool black;
    private int GamePly { get; set; }

    private Position(Piece[] board, int[, ] hands, bool black)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Position を実装してください。");
    }

    public static Position Start()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: Start を実装してください。");
    }

    public static Position FromCommand(string[] words)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: FromCommand を実装してください。");
    }

    private static (Position State, int Cursor) ReadCommandStart(string[] words)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: ReadCommandStart を実装してください。");
    }

    private Move FindLegalMove(string usi)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: FindLegalMove を実装してください。");
    }

    private static Piece[] ReadBoard(Board source)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: ReadBoard を実装してください。");
    }

    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: ReadSfen を実装してください。");
    }

    public bool BlackToMove
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step05: BlackToMove を実装してください。");
        }
    }

    public IEnumerable<Move> AllLegalMoves()
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: AllLegalMoves を実装してください。");
    }

    public Position After(Move move)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step05: After を実装してください。");
    }

    internal bool ResearchInCheck
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step05: ResearchInCheck を実装してください。");
        }
    }
}
