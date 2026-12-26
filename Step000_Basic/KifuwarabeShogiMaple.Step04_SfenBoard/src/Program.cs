string placement = args.Length == 0
    ? "4k4/9/9/9/4P4/9/9/9/4K4"
    : args[0].Split(' ')[0];
BoardText.Print(SfenBoard.Read(placement));
