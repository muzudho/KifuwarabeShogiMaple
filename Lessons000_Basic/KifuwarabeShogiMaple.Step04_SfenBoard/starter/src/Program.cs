// 準備済み：コマンドラインからSFEN盤面を受け取る入口。
string placement = args.Length == 0
    ? "4k4/9/9/9/9/9/9/9/4K4"
    : args[0].Split(' ')[0];
SfenBoardExample.Show(placement);
