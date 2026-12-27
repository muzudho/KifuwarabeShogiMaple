// この段階は駒の配置だけを読む。手番・持ち駒・指し手の合法性はまだ扱わない。
internal static class SfenBoard
{
    public static Board Read(string placement)
    {
        var ranks = placement.Split('/');
        if (ranks.Length != 9)
            throw new FormatException("SFEN requires nine ranks.");

        var board = new Board();
        for (int rank = 0; rank < 9; rank++)
        {
            int file = 0;
            bool promoted = false;
            foreach (char symbol in ranks[rank])
            {
                if (!promoted && symbol is >= '1' and <= '9')
                {
                    file += symbol - '0';
                    if (file > 9)
                        throw new FormatException("Invalid SFEN rank width.");
                    continue;
                }
                if (!promoted && symbol == '+')
                {
                    promoted = true;
                    continue;
                }
                if (!"PLNSGBRKplnsgbrk".Contains(symbol) || file >= 9
                    || promoted && !"PLNSBRplnsbr".Contains(symbol))
                    throw new FormatException("Invalid SFEN piece.");

                board[file++, rank] = (promoted ? "+" : "") + symbol;
                promoted = false;
            }
            if (file != 9 || promoted)
                throw new FormatException("Invalid SFEN rank width.");
        }
        return board;
    }
}
