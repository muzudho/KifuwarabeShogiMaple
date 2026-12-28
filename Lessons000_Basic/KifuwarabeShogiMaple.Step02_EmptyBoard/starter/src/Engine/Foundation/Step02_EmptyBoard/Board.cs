// Step02: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class Board
{
    private readonly string[] squares = new string[81];
    public Board()
    {
        // TODO[Step02-01]-[00]: ■ 実装：81マスを空の状態で用意する。
        // TODO[Step02-01]-[01]: ・ ヒント：squaresは宣言済みのstring配列。配列を作り直す必要はない。
        // TODO[Step02-01]-[02]: ・ ヒント：Array.Fillで各マスを同じ文字列にできる。空マスの表記はピリオド。
        throw new System.NotImplementedException("Step02: Board を実装してください。");
    }

    public string this[int file, int rank]
    {
        get
        {
            // TODO[Step02-03]-[00]: ■ 実装：Indexを使ってマスの内容を読む。
            // TODO[Step02-03]-[01]: ・ ヒント：Index(file, rank)を使うと、配列のどの要素を読むかが分かる。
            // TODO[Step02-03]-[02]: ・ ヒント：squaresの該当要素をreturnする。getは書き換えを行わない。
            throw new System.NotImplementedException("Step02: this[...].get を実装してください。");
        }

        set
        {
            // TODO[Step02-04]-[00]: ■ 実装：Indexを使ってマスの内容を書き換える。
            // TODO[Step02-04]-[01]: ・ ヒント：setの中では、代入された値をvalueという名前で受け取れる。
            // TODO[Step02-04]-[02]: ・ ヒント：Index(file, rank)で求めたsquaresの要素へvalueを代入する。
            throw new System.NotImplementedException("Step02: this[...].set を実装してください。");
        }
    }

    private static int Index(int file, int rank)
    {
        // TODO[Step02-02]-[00]: ■ 実装：筋と段を配列の位置に変換する。
        // TODO[Step02-02]-[01]: ・ ヒント：fileとrankはどちらも0～8。範囲外はArgumentOutOfRangeExceptionで知らせる。
        // TODO[Step02-02]-[02]: ・ ヒント：１段に９マスある。段数分の９マスに、筋の位置を足す。
        throw new System.NotImplementedException("Step02: Index を実装してください。");
    }
}
