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
