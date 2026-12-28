// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class MaterialGainUsiProgram : RandomMoveUsiProgram
{
    protected override string Name => "Kifuwarabe Shogi Maple MaterialGain";

    protected override string ChooseMove()
    {
        // 準備済み[Step07-06]：通信から駒得方策への取り次ぎ。（実装不要）
        return new MaterialGainPolicy(position).ChooseMove();
    }
}
