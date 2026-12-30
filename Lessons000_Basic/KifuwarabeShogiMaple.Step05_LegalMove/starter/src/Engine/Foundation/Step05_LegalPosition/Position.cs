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
        // 準備済み[Step05-10]：局面のデータをフィールドへ保存する初期化。（実装不要）
        this.board = board;
        this.hands = hands;
        this.black = black;
    }

    /// <summary>平手から指し手を調べ始めるための局面を作ります。</summary>
    /// <returns>持ち駒なし・先手番の平手初期局面。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい局面を作ります。
    ///         既存の局面は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    public static Position Start()
    {
        // TODO[Step05-13]-[00]: ■ 実装：平手初期局面を作る。
        throw new System.NotImplementedException("Step05: Start を実装してください。");
    }

    /// <summary>GUIが指定した局面を再現するために、開始局面から着手列を反映します。</summary>
    /// <param name="words">
    ///     <pre>
    ///         positionという先頭語を除いた配列。
    ///
    ///         例：["startpos", "moves", "7g7f"]。
    ///     </pre>
    /// </param>
    /// <returns>着手列を反映した現在局面。呼び出し側はこれを次の思考に使います。不正な入力や着手はFormatException。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい局面を作ります。
    ///         入力配列は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    public static Position FromCommand(string[] words)
    {
        // TODO[Step05-27]-[00]: ■ 実装：入力された初期局面と指し手列から、現在の局面を作る。
        throw new System.NotImplementedException("Step05: FromCommand を実装してください。");
    }

    /// <summary>局面指定を読む最初の処理として、開始局面と、後続の入力を読む位置を返します。</summary>
    /// <param name="words">
    ///     <pre>
    ///         GUIの局面指定から、先頭のpositionを除いた配列。
    ///
    ///         例：["startpos", "moves", "7g7f"]。
    ///         sfen形式では手数まで含みます。
    ///     </pre>
    /// </param>
    /// <returns>
    ///     <pre>
    ///         開始局面Stateと、まだ読んでいない語の位置Cursor。
    ///         呼び出し側はCursorから後続の着手列を読みます。
    ///         不正な入力はFormatException。
    ///     </pre>
    /// </returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい局面を作ります。
    ///         入力配列は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static (Position State, int Cursor) ReadCommandStart(string[] words)
    {
        // 準備済み[Step05-15]：SFENの解析は完成済みの部品として使います。
        if (words is ["startpos", ..])
            return (Start(), 1);
        if (words is ["sfen", var placement, var turn, var inventory, var moveNumber, ..]
            && int.TryParse(moveNumber, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number >= 1)
        {
            var state = ReadSfen(placement, turn, inventory);
            state.GamePly = number - 1;
            return (state, 5);
        }
        throw new FormatException("Expected position startpos or position sfen.");
    
    }

    /// <summary>GUIから届いた指し手を局面へ反映するために、同じUSI表記の合法手を探します。</summary>
    /// <param name="usi">
    ///     <pre>
    ///         指し手だけのUSI文字列。
    ///
    ///         例：「7g7f」。
    ///         通信コマンド名は含めません。
    ///     </pre>
    /// </param>
    /// <returns>
    ///     <pre>
    ///         入力のUSI表記と一致する合法手。
    ///         呼び出し側はその手を局面へ反映できます。
    ///         一致する合法手がなければFormatException。
    ///     </pre>
    /// </returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private Move FindLegalMove(string usi)
    {
        // TODO[Step05-26]-[00]: ■ 実装：USI文字列に合う合法手を探す。
        throw new System.NotImplementedException("Step05: FindLegalMove を実装してください。");
    }

    /// <summary>局面の計算に使えるように、文字で表した盤を駒の配列へ変換します。</summary>
    /// <param name="source">配置の読込処理が作った正常な９×９の盤。各マスは駒や空マスを示す文字列です。</param>
    /// <returns>局面の計算で使う81要素の駒配列。入力の盤と同じマス順です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい配列を作ります。
    ///         入力の盤は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static Piece[] ReadBoard(Board source)
    {
        // TODO[Step05-12]-[00]: ■ 実装：文字で表した盤をPieceの配列へ変換する。
        throw new System.NotImplementedException("Step05: ReadBoard を実装してください。");
    }

    /// <summary>任意の配置から指し手を調べ始めるために、SFENから局面を作ります。</summary>
    /// <param name="placement">SFENの盤面部分。</param>
    /// <param name="turn">SFENの手番部分。</param>
    /// <param name="inventory">SFENの持ち駒部分。手番と持ち駒の表記は共通資料を参照。</param>
    /// <returns>指し手を調べ始める局面。不正な入力はFormatExceptionで呼び出し側へ知らせます。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい局面を作ります。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「駒・指し手・合法手・局面操作」。
    ///     </pre>
    /// </remarks>
    private static Position ReadSfen(string placement, string turn, string inventory)
    {
        // 準備済み[Step05-14]：SFENの解析は完成済みの部品として使います。
        if (turn is not ("b" or "w"))
            throw new FormatException("SFEN requires side b or w.");
        var board = ReadBoard(SfenBoard.Read(placement));
        var hands = new int[2, 8];
        if (board.Count(p => p.Kind == PieceKind.King && p.Black) != 1 ||
            board.Count(p => p.Kind == PieceKind.King && !p.Black) != 1)
            throw new FormatException("SFEN requires one king per side.");
        if (inventory != "-")
        {
            var count = 0;
            foreach (var symbol in inventory)
            {
                if (symbol is >= '0' and <= '9')
                {
                    count = count * 10 + symbol - '0';
                    if (count is < 1 or > 18)
                        throw new FormatException("Invalid SFEN hand count.");
                    continue;
                }
                var kind = ReadPiece(symbol);
                if (kind is PieceKind.Empty or PieceKind.King)
                    throw new FormatException("Invalid piece in hand.");
                ref var quantity = ref hands[Side(char.IsUpper(symbol)), (int)kind];
                if (quantity != 0)
                    throw new FormatException("Duplicate SFEN hand piece.");
                quantity = Math.Max(1, count);
                count = 0;
            }
            if (count != 0)
                throw new FormatException("SFEN hand count needs a piece.");
        }
        return new(board, hands, turn == "b");
    
    }

    public bool BlackToMove
    {
        get
        {
            // 準備済み[Step05-11]：保持した手番を公開するアクセサー。（実装不要）
            return black;
        }
    }

    public IEnumerable<Move> AllLegalMoves()
    {
        // 準備済み[Step05-23]：合法手を公開するだけの取り次ぎ。（実装不要）
        return LegalMoves();
    }

    public Position After(Move move)
    {
        // 準備済み[Step05-24]：局面を進める処理を公開するだけの取り次ぎ。（実装不要）
        return Apply(move);
    }

    internal bool ResearchInCheck
    {
        get
        {
            // 準備済み[Step05-25]：王手の判定を公開するだけの取り次ぎ。（実装不要）
            return InCheck(black);
        }
    }
}
