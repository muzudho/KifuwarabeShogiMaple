// Step01: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class ResignUsiProgram
{
    protected virtual string Name => "Kifuwarabe Shogi Maple Resign";

    protected virtual string ChooseMove()
    {
        // TODO[Step01-02]-[00]: ■ 実装：投了の方策に指し手を問い合わせる。
        // TODO[Step01-02]-[01]: ・ ヒント：new ResignPolicy()で方策のインスタンスを作れる。
        // TODO[Step01-02]-[02]: ・ ヒント：作った方策のChooseMove()を呼び、その戻り値を呼び出し元へ返す。
        throw new System.NotImplementedException("Step01: ChooseMove を実装してください。");
    }

    public void Run()
    {
        // TODO[Step01-04]-[00]: ■ 実装：標準入力を１行ずつ読み、HandleCommandに渡す。
        // TODO[Step01-04]-[01]: ・ ヒント：Console.ReadLine()は１行をstring?で返す。nullは入力の終わり、空文字列は空行。
        // TODO[Step01-04]-[02]: ・ ヒント：SplitとRemoveEmptyEntriesで語に分け、空ならcontinue。HandleCommandがfalseなら終了し、返事の後はConsole.Out.Flush()。
        throw new System.NotImplementedException("Step01: Run を実装してください。");
    }

    protected virtual bool HandleCommand(string[] words)
    {
        // TODO[Step01-03]-[00]: ■ 実装：usi・isready・go・quitへの返事と、続行するかどうかを決める。
        // TODO[Step01-03]-[01]: ・ ヒント：words[0]をswitchで振り分ける。返事はConsole.WriteLine()で出す。
        // TODO[Step01-03]-[02]: ・ ヒント：quitだけfalseを返し、それ以外はtrue。go mateの判別前にwords.Lengthを確認する。
        throw new System.NotImplementedException("Step01: HandleCommand を実装してください。");
    }
}
