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
        // TODO[Step05-10]-[01]: ・ ヒント：引数のboard・hands・blackに対応するフィールドが宣言済み。
        // TODO[Step05-10]-[02]: ・ ヒント：引数とフィールドが同名なら、this.boardのように区別できる。
        throw new System.NotImplementedException("Step05: Position を実装してください。");
    }

    public static Position Start()
    {
        // TODO[Step05-13]-[00]: ■ 実装：平手初期局面を作る。
        // TODO[Step05-13]-[01]: ・ ヒント：InitialBoard.Create()で平手の盤、ReadBoardでPiece配列を作れる。
        // TODO[Step05-13]-[02]: ・ ヒント：持ち駒は双方なし、先手番。Positionのコンストラクターへ渡す。
        throw new System.NotImplementedException("Step05: Start を実装してください。");
    }

    public static Position FromCommand(string[] words)
    {
        // TODO[Step05-27]-[00]: ■ 実装：入力された初期局面と指し手列から、現在の局面を作る。
        // TODO[Step05-27]-[01]: ・ ヒント：ReadCommandStartで最初の局面と続きの位置を得る。
        // TODO[Step05-27]-[02]: ・ ヒント：movesの後を順番にFindLegalMoveとApplyへ渡す。配列末尾と不正な語に注意する。
        throw new System.NotImplementedException("Step05: FromCommand を実装してください。");
    }

    private static (Position State, int Cursor) ReadCommandStart(string[] words)
    {
        // TODO[Step05-15]-[00]: ■ 実装：startposとsfenを読み分け、続きの入力位置も返す。
        // TODO[Step05-15]-[01]: ・ ヒント：wordsの先頭がstartposならStart、sfenならReadSfenを使う。
        // TODO[Step05-15]-[02]: ・ ヒント：局面だけでなく、次に読む語の位置もタプルで返す。手数の数値の検査を忘れない。
        throw new System.NotImplementedException("Step05: ReadCommandStart を実装してください。");
    }

    private Move FindLegalMove(string usi)
    {
        // TODO[Step05-26]-[00]: ■ 実装：USI文字列に合う合法手を探す。
        // TODO[Step05-26]-[01]: ・ ヒント：LegalMovesをforeachでたどり、各MoveのToUsi()を入力文字列と比べる。
        // TODO[Step05-26]-[02]: ・ ヒント：合う手を返し、最後まで見つからなければFormatExceptionで不正な手を知らせる。
        throw new System.NotImplementedException("Step05: FindLegalMove を実装してください。");
    }

    private static Piece[] ReadBoard(Board source)
    {
        // TODO[Step05-12]-[00]: ■ 実装：文字で表した盤をPieceの配列へ変換する。
        // TODO[Step05-12]-[01]: ・ ヒント：source[file, rank]は駒の文字列。空マスはピリオド。
        // TODO[Step05-12]-[02]: ・ ヒント：ReadPiece・Promoted・char.IsUpperを使い、Pieceをrank * 9 + fileへ格納する。
        throw new System.NotImplementedException("Step05: ReadBoard を実装してください。");
    }

    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        // TODO[Step05-14]-[00]: ■ 実装：盤・手番・持ち駒を読んで局面を作る。
        // TODO[Step05-14]-[01]: ・ ヒント：SfenBoard.ReadとReadBoardを使えば、盤の部分を読み込める。
        // TODO[Step05-14]-[02]: ・ ヒント：手番のb/w、持ち駒の枚数、双方の玉が１枚ずつあることを確認する。
        throw new System.NotImplementedException("Step05: ReadSfen を実装してください。");
    }

    public bool BlackToMove
    {
        get
        {
            // TODO[Step05-11]-[00]: ■ 実装：先手番かどうかを返す。
            // TODO[Step05-11]-[01]: ・ ヒント：blackフィールドが手番を保持している。
            // TODO[Step05-11]-[02]: ・ ヒント：boolをそのまま呼び出し元に返すだけでよい。
            throw new System.NotImplementedException("Step05: BlackToMove を実装してください。");
        }
    }

    public IEnumerable<Move> AllLegalMoves()
    {
        // TODO[Step05-23]-[00]: ■ 実装：合法手の一覧を外へ公開する。
        // TODO[Step05-23]-[01]: ・ ヒント：内部のLegalMoves()が合法手を列挙する。
        // TODO[Step05-23]-[02]: ・ ヒント：その列挙結果を外へ返す入口にする。ここで同じ判定をもう一度書かない。
        throw new System.NotImplementedException("Step05: AllLegalMoves を実装してください。");
    }

    public Position After(Move move)
    {
        // TODO[Step05-24]-[00]: ■ 実装：１手進める処理を外へ公開する。
        // TODO[Step05-24]-[01]: ・ ヒント：内部のApply(move)が新しい局面を作る。
        // TODO[Step05-24]-[02]: ・ ヒント：Applyの戻り値をそのまま返す。元のPositionを書き換えない。
        throw new System.NotImplementedException("Step05: After を実装してください。");
    }

    internal bool ResearchInCheck
    {
        get
        {
            // TODO[Step05-25]-[00]: ■ 実装：手番側の玉が王手されているかを外へ公開する。
            // TODO[Step05-25]-[01]: ・ ヒント：InCheckは、どちらの玉を調べるかをboolで受け取る。
            // TODO[Step05-25]-[02]: ・ ヒント：現在の手番を保持するblackを使って問い合わせる。
            throw new System.NotImplementedException("Step05: ResearchInCheck を実装してください。");
        }
    }
}
