// Step01: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class ResignUsiProgram
{
    protected virtual string Name => "Kifuwarabe Shogi Maple Resign";

    protected virtual string ChooseMove()
    {
        // TODO[Step01-02]-[00]: ■ 実装：投了の方策に指し手を問い合わせる。
        // 補足：方策から受け取った値を返す担当です。通信行の組み立てや標準出力への送信は行いません。
        throw new System.NotImplementedException("Step01: ChooseMove を実装してください。");
    }

    public void Run()
    {
        // TODO[Step01-04]-[00]: ■ 実装：標準入力を１行ずつ読み、HandleCommandに渡す。
        throw new System.NotImplementedException("Step01: Run を実装してください。");
    }

    protected virtual bool HandleCommand(string[] words)
    {
        // TODO[Step01-03]-[00]: ■ 実装：usi・isready・go・quitへの返事と、続行するかどうかを決める。
        // 補足：ここは通信担当です。方策から受け取った値に必要なコマンド名を付け、１行の応答として送信します。
        throw new System.NotImplementedException("Step01: HandleCommand を実装してください。");
    }
}
