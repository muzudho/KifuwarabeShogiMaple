internal sealed class MaterialGainUsiProgram : RandomMoveUsiProgram
{
    protected override string Name => "Kifuwarabe Shogi Maple MaterialGain";
    protected override string ChooseMove() => new MaterialGainPolicy(position).ChooseMove();
}
