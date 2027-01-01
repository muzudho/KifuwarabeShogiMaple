// NODE[1]: 盤のマスを格納する
internal sealed class Board
{
    private readonly string[] squares = new string[81];

    public Board()
    {
        Array.Fill(squares, ".");
    }

    public string this[int file, int rank]
    {
        get => squares[Index(file, rank)];
        set => squares[Index(file, rank)] = value;
    }

    private static int Index(int file, int rank)
    {
        if (file is < 0 or >= 9 || rank is < 0 or >= 9)
            throw new ArgumentOutOfRangeException(nameof(file), "盤の座標は0～8です。");
        return rank * 9 + file;
    }
}

// NODE[2]: 平手の初期配置を作る
internal static class InitialBoard
{
    public static Board Create()
    {
        var board = new Board();
        string[] ranks =
        [
            "lnsgkgsnl",
            ".r.....b.",
            "ppppppppp",
            ".........",
            ".........",
            ".........",
            "PPPPPPPPP",
            ".B.....R.",
            "LNSGKGSNL"
        ];
        for (int rank = 0; rank < 9; rank++)
            for (int file = 0; file < 9; file++)
                board[file, rank] = ranks[rank][file].ToString();
        return board;
    }
}

// NODE[3]: SFENの盤面部分を読む
// SFENの盤面部分を読む。手番・持ち駒・局面の合法性はPositionが扱う。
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
