// 準備済み：途中の問を外から確認するための入口。
if (args.Length >= 3 && args[0] == "--lesson-exercise")
{
    if (args[1] == "1")
        Console.WriteLine(SfenBoard.ReadEmptyCount(args[2][0]));
    else if (args[1] == "2")
    {
        Board board = new Board();
        SfenBoard.ReadRank(board, 4, args[2]);
        BoardText.Print(board);
    }
    else
        throw new ArgumentException("途中の確認は1か2を指定してください。");
    return;
}
string placement = args.Length == 0
    ? "4k4/9/9/9/9/9/9/9/4K4"
    : args[0].Split(' ')[0];
BoardText.Print(SfenBoard.Read(placement));
