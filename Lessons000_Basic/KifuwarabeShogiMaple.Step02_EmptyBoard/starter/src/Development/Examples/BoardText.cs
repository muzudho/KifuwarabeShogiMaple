// Step02: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal static class BoardText
{
    public static void Print(Board board)
    {
        // 準備済み[Step02-05]：完成した盤を確認するための表示用具。（実装不要）
        Console.WriteLine("   9  8  7  6  5  4  3  2  1");
        for (int rank = 0; rank < 9; rank++)
        {
            Console.Write((char)('a' + rank) + " ");
            for (int file = 0; file < 9; file++)
                Console.Write(board[file, rank].PadLeft(2) + " ");
            Console.WriteLine();
        }
    }
}
