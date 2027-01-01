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
