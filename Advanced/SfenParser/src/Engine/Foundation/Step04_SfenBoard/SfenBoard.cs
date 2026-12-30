// Step04: 小さな処理を完成させ、次の問で組み合わせます。
internal static class SfenBoard
{
    /// <summary>数字１文字を、空マスの数に変える。</summary>
    /// <param name="digit">空マス数の候補の１文字。</param>
    /// <returns>1～9の整数。それ以外の文字はFormatException。</returns>
    /// <example>
    ///     <pre>
    ///         '1' → 1
    ///         '4' → 4
    ///         '9' → 9
    ///     </pre>
    /// </example>
    /// <remarks>
    ///     <pre>
    ///         副作用：盤を変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    public static int ReadEmptyCount(char digit)
    {
        // TODO[Parser-01]-[00]: ■ 実装：数字１文字を、空マスの数に変える。
        // 実装要件：数字の文字1～9を整数1～9へ変える。0や数字以外はFormatExceptionにする。
        throw new System.NotImplementedException("Step04: ReadEmptyCount を実装してください。");
    }

    /// <summary>１段分の文字列を読み、盤の指定した段に駒を置く。</summary>
    /// <param name="board">書き込み先の、すべて空の盤。</param>
    /// <param name="rank">書き込む段番号。0～8。</param>
    /// <param name="row">
    ///     <pre>
    ///         １段分の文字列。
    ///
    ///         例：「4k4」。
    ///         /は含みません。
    ///     </pre>
    /// </param>
    /// <example>rowが「4k4」、rankが0なら、board[4, 0]に「k」を置きます。</example>
    /// <remarks>
    ///     <pre>
    ///         副作用：渡された盤の指定した段へ駒を書き込みます。
    ///         出力はしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    public static void ReadRank(Board board, int rank, string row)
    {
        // TODO[Parser-02]-[00]: ■ 実装：１段分の文字列を読み、盤の指定した段に駒を置く。
        // 実装要件：数字の個数はReadEmptyCountで求め、空マスの分だけfileを進める。駒はReadPieceTokenで文字列にしてboard[file, rank]へ置き、fileを１つ進める。
        // 実装要件：書き込み前の盤外と、段を読み終えた時点のマス数の過不足はFormatExceptionにする。入力例は数字・K・k。玉の枚数は調べない。
        throw new System.NotImplementedException("Step04: ReadRank を実装してください。");
    }

    /// <summary>１段を読む処理を使って、９段分の盤を作って返す。</summary>
    /// <param name="placement">/で区切られた９段分の文字列。</param>
    /// <returns>配置を終えた新しい盤。段数が違えばFormatException。</returns>
    /// <example>「4k4/9/9/9/9/9/9/9/4K4」なら、上段の中央にk、下段の中央にKを置きます。</example>
    /// <remarks>
    ///     <pre>
    ///         副作用：新しい盤を作ります。
    ///         入力文字列は変更しません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    public static Board Read(string placement)
    {
        // 準備済み：盤の作成と段分け。１段の読み取りは前の問で作りました。
        Board board = new Board();
        string[] rows = placement.Split('/');
        if (rows.Length != 9)
            throw new FormatException("盤面には９段必要です。");
        // TODO[Parser-03]-[00]: ■ 実装：１段を読む処理を使って、９段分の盤を作って返す。
        // 実装要件：用意済みのrowsを、rankが0～8の順にReadRank(board, rank, rows[rank])へ渡す。最後にboardを返す。
        throw new System.NotImplementedException("Step04: Read を実装してください。");
    }

    /// <summary>成っていない駒の文字を確認し、盤へ置く文字列を返します。</summary>
    /// <param name="piece">
    ///     <pre>
    ///         駒を表す候補の１文字。
    ///
    ///         例：P、p、K、k。
    ///         不正な文字が渡る場合もあります。
    ///     </pre>
    /// </param>
    /// <returns>対応する駒なら、その１文字のstring。不正な文字ならFormatException。</returns>
    /// <example>
    ///     <pre>
    ///         P → "P"
    ///         p → "p"
    ///         x → FormatException
    ///     </pre>
    /// </example>
    /// <remarks>
    ///     <pre>
    ///         副作用：盤も入力も変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    private static string ReadUnpromotedPiece(char piece)
    {
        // TODO[Parser-04]-[00]: ■ 実装：成っていない駒１文字を読み、不正な文字を拒否する。
        // 実装要件：成っていない全種類の駒を受け付け、大文字・小文字を変えずに１文字のstringを返す。
        // 実装要件：数字・+・その他の文字は、このメソッドではFormatExceptionにする。数字や+の振り分けは準備済みの道具が担当する。
        throw new System.NotImplementedException("Step04: ReadUnpromotedPiece を実装してください。");
    }

    /// <summary>成れる駒か確認し、成駒の文字列を返します。</summary>
    /// <param name="piece">
    ///     <pre>
    ///         SFENの+の直後の１文字。
    ///         +自体は含みません。
    ///
    ///         例：P、p、K。
    ///     </pre>
    /// </param>
    /// <returns>成れる駒なら+付きのstring。成れない駒や不正な文字ならFormatException。</returns>
    /// <example>
    ///     <pre>
    ///         P → "+P"
    ///         p → "+p"
    ///         K → FormatException
    ///     </pre>
    /// </example>
    /// <remarks>
    ///     <pre>
    ///         副作用：盤も入力も変更せず、出力もしません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「SFEN盤面の読込」。
    ///     </pre>
    /// </remarks>
    private static string ReadPromotedPiece(char piece)
    {
        // TODO[Parser-05]-[00]: ■ 実装：成駒を表す文字列を作り、成れない駒を拒否する。
        // 実装要件：+の直後の１文字を受け取り、成れる駒なら+を付けたstringを返す。大文字・小文字を保つ。
        // 実装要件：玉・金・その他の文字はFormatExceptionにする。末尾の+の検出は準備済みのReadTokensが担当する。
        throw new System.NotImplementedException("Step04: ReadPromotedPiece を実装してください。");
    }

    /// <summary>準備済み：１段を数字１文字か駒１枚のstringに区切って順に返します。</summary>
    /// <param name="row">１段分。例：「4k4」「4+P4」。</param>
    /// <returns>例：「4+P4」なら「4」「+P」「4」。末尾の+はFormatException。</returns>
    private static IEnumerable<string> ReadTokens(string row)
    {
        for (int offset = 0; offset < row.Length; offset++)
        {
            char ch = row[offset];
            if (ch == '+')
            {
                if (++offset == row.Length)
                    throw new FormatException("+の後に駒文字が必要です。");
                yield return "+" + row[offset];
            }
            else
                yield return ch.ToString();
        }
    }

    /// <summary>準備済み：駒１枚を盤に入れる文字列にします。盤には書き込みません。</summary>
    /// <param name="token">ReadTokensが返した数字以外の要素。例：「k」「P」「+P」。</param>
    /// <returns>盤の１マスへ入れる文字列。不正な駒はFormatException。</returns>
    private static string ReadPieceToken(string token)
    {
        if (token.Length == 2 && token[0] == '+')
            return ReadPromotedPiece(token[1]);
        char piece = token[0];
        if (piece is 'K' or 'k')
            return piece.ToString();
        return ReadUnpromotedPiece(piece);
    }
}
