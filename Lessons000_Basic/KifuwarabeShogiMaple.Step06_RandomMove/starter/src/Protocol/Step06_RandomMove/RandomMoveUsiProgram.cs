// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMoveUsiProgram : ResignUsiProgram
{
    protected Position position = Position.Start();
    protected override string Name => "Kifuwarabe Shogi Maple RandomMove";

    protected override string ChooseMove()
    {
        // TODO[Step06-04]-[00]: ■ 実装：現在の局面をランダム方策へ渡す。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }

    protected override bool HandleCommand(string[] words)
    {
        // TODO[Step06-05]-[00]: ■ 実装：positionを受け取り、それ以外はStep01の処理へ渡す。
        throw new System.NotImplementedException("Step06: HandleCommand を実装してください。");
    }
}
