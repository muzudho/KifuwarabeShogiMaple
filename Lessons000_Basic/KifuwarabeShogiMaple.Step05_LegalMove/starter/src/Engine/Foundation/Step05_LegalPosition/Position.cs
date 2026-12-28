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
        // TODO[Step05-10]-[00]: ■ 実装：盤・持ち駒・手番を保持する。
        throw new System.NotImplementedException("Step05: Position を実装してください。");
    }

    public static Position Start()
    {
        // TODO[Step05-13]-[00]: ■ 実装：平手初期局面を作る。
        throw new System.NotImplementedException("Step05: Start を実装してください。");
    }

    public static Position FromCommand(string[] words)
    {
        // TODO[Step05-27]-[00]: ■ 実装：入力された初期局面と指し手列から、現在の局面を作る。
        throw new System.NotImplementedException("Step05: FromCommand を実装してください。");
    }

    private static (Position State, int Cursor) ReadCommandStart(string[] words)
    {
        // TODO[Step05-15]-[00]: ■ 実装：startposとsfenを読み分け、続きの入力位置も返す。
        throw new System.NotImplementedException("Step05: ReadCommandStart を実装してください。");
    }

    private Move FindLegalMove(string usi)
    {
        // TODO[Step05-26]-[00]: ■ 実装：USI文字列に合う合法手を探す。
        throw new System.NotImplementedException("Step05: FindLegalMove を実装してください。");
    }

    private static Piece[] ReadBoard(Board source)
    {
        // TODO[Step05-12]-[00]: ■ 実装：文字で表した盤をPieceの配列へ変換する。
        throw new System.NotImplementedException("Step05: ReadBoard を実装してください。");
    }

    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        // TODO[Step05-14]-[00]: ■ 実装：盤・手番・持ち駒を読んで局面を作る。
        throw new System.NotImplementedException("Step05: ReadSfen を実装してください。");
    }

    public bool BlackToMove
    {
        get
        {
            // TODO[Step05-11]-[00]: ■ 実装：先手番かどうかを返す。
            throw new System.NotImplementedException("Step05: BlackToMove を実装してください。");
        }
    }

    public IEnumerable<Move> AllLegalMoves()
    {
        // TODO[Step05-23]-[00]: ■ 実装：合法手の一覧を外へ公開する。
        throw new System.NotImplementedException("Step05: AllLegalMoves を実装してください。");
    }

    public Position After(Move move)
    {
        // TODO[Step05-24]-[00]: ■ 実装：１手進める処理を外へ公開する。
        throw new System.NotImplementedException("Step05: After を実装してください。");
    }

    internal bool ResearchInCheck
    {
        get
        {
            // TODO[Step05-25]-[00]: ■ 実装：手番側の玉が王手されているかを外へ公開する。
            throw new System.NotImplementedException("Step05: ResearchInCheck を実装してください。");
        }
    }
}
