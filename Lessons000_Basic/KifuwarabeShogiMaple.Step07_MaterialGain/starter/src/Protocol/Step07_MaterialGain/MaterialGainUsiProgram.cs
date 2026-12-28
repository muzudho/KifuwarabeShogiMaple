// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed class MaterialGainUsiProgram : RandomMoveUsiProgram
{
    protected override string Name => "Kifuwarabe Shogi Maple MaterialGain";

    protected override string ChooseMove()
    {
        // TODO[Step07-06]-[00]: ■ 実装：ランダム方策の代わりに駒得方策へ問い合わせる。
        // TODO[Step07-06]-[01]: ・ ヒント：MaterialGainPolicyもChooseMove()を持つ方策として使える。
        // TODO[Step07-06]-[02]: ・ ヒント：現在の局面で方策を作り、そのChooseMove()を呼び出す。
        throw new System.NotImplementedException("Step07: ChooseMove を実装してください。");
    }
}
