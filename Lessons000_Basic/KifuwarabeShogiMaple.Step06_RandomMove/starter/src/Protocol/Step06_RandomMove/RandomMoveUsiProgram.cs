// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMoveUsiProgram : ResignUsiProgram
{
    protected Position position = Position.Start();
    protected override string Name => "Kifuwarabe Shogi Maple RandomMove";

    protected override string ChooseMove()
    {
        // TODO[Step06-04]-[00]: ■ 実装：現在の局面をランダム方策へ渡す。
        // TODO[Step06-04]-[01]: ・ ヒント：現在の局面を渡してRandomMovePolicyを作れる。
        // TODO[Step06-04]-[02]: ・ ヒント：方策のChooseMove()の結果を返す。通信への出力は呼び出し元が担当する。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }

    protected override bool HandleCommand(string[] words)
    {
        // TODO[Step06-05]-[00]: ■ 実装：positionを受け取り、それ以外はStep01の処理へ渡す。
        // TODO[Step06-05]-[01]: ・ ヒント：positionコマンドでは、入力の残りをPosition.FromCommandへ渡す。
        // TODO[Step06-05]-[02]: ・ ヒント：対応しないコマンドはbase.HandleCommand(words)へ渡し、Step01の返事を引き継ぐ。
        throw new System.NotImplementedException("Step06: HandleCommand を実装してください。");
    }
}
