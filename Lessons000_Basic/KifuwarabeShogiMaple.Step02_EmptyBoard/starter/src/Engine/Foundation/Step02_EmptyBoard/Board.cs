// Step02: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class Board
{
    private readonly string[] squares = new string[81];
    public Board()
    {
        // TODO[Step02-01]-[00]: ■ 実装：81マスを空の状態で用意する。
        throw new System.NotImplementedException("Step02: Board を実装してください。");
    }

    public string this[int file, int rank]
    {
        get
        {
            // TODO[Step02-03]-[00]: ■ 実装：Indexを使ってマスの内容を読む。
            throw new System.NotImplementedException("Step02: this[...].get を実装してください。");
        }

        set
        {
            // TODO[Step02-04]-[00]: ■ 実装：Indexを使ってマスの内容を書き換える。
            throw new System.NotImplementedException("Step02: this[...].set を実装してください。");
        }
    }

    private static int Index(int file, int rank)
    {
        // TODO[Step02-02]-[00]: ■ 実装：筋と段を配列の位置に変換する。
        throw new System.NotImplementedException("Step02: Index を実装してください。");
    }
}
