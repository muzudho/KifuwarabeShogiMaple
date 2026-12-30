// 完成済みのSFENパーサー。初回はReadの引数と戻り値だけを使います。
internal static class SfenBoard
{
    public static int ReadEmptyCount(char digit)
    {
        // 準備済み[Step04-01]：SFENパーサーの内部です。初回は実装不要。
        if (digit < '1' || digit > '9') throw new FormatException("空マス数は1～9です。");
        return digit - '0';
    }
    public static void ReadRank(Board board, int rank, string row)
    {
        // 準備済み[Step04-02]：SFENパーサーの内部です。初回は実装不要。
        int file = 0;
        foreach (string token in ReadTokens(row))
        {
            if (token.Length == 1 && token[0] >= '1' && token[0] <= '9')
                file += ReadEmptyCount(token[0]);
            else
            {
                if (file >= 9) throw new FormatException("１段は９マスです。");
                board[file, rank] = ReadPieceToken(token);
                file++;
            }
            if (file > 9) throw new FormatException("１段は９マスです。");
        }
        if (file != 9) throw new FormatException("１段は９マスです。");
    }
    /// <summary>SFENの盤面部分を読み、新しい盤を返します。内部の実装は学習対象外です。</summary>
    /// <param name="placement">盤面部分だけ。例：「4k4/9/9/9/9/9/9/9/4K4」。</param>
    /// <returns>読み込んだBoard。不正な書式ならFormatException。出力はしません。</returns>
    public static Board Read(string placement)
    {
        // 準備済み：盤の作成・段分け・駒の配置をまとめて行います。
        Board board = new Board();
        string[] rows = placement.Split('/');
        if (rows.Length != 9)
            throw new FormatException("盤面には９段必要です。");
        // 準備済み[Step04-03]：SFENパーサーの内部です。初回は実装不要。
        for (int rank = 0; rank < rows.Length; rank++)
            ReadRank(board, rank, rows[rank]);
        return board;
    }
    private static string ReadUnpromotedPiece(char piece)
    {
        // 準備済み[Step04-04]：SFENパーサーの内部です。初回は実装不要。
        if (!"PLNSGBRKplnsgbrk".Contains(piece)) throw new FormatException("不正な駒文字です。");
        return piece.ToString();
    }
    private static string ReadPromotedPiece(char piece)
    {
        // 準備済み[Step04-05]：SFENパーサーの内部です。初回は実装不要。
        if (!"PLNSBRplnsbr".Contains(piece)) throw new FormatException("成れない駒です。");
        return "+" + piece;
    }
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
