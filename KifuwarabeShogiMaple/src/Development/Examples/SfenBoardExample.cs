internal static class SfenBoardExample
{
    public static void Show(string placement)
    {
        Board board = SfenBoard.Read(placement);
        BoardText.Print(board);
    }
}
