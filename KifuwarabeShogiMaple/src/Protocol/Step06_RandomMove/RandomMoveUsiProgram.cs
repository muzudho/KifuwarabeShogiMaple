internal class RandomMoveUsiProgram : ResignUsiProgram
{
    protected Position position = Position.Start();
    protected override string Name => "Kifuwarabe Shogi Maple RandomMove";
    protected override string ChooseMove() => new RandomMovePolicy(position).ChooseMove();

    protected override bool HandleCommand(string[] words)
    {
        if (words[0] == "usinewgame")
        {
            position = Position.Start();
            return true;
        }
        if (words[0] == "position")
        {
            try
            {
                position = Position.FromCommand(words[1..]);
            }
            catch (FormatException error)
            {
                Console.WriteLine("info string " + error.Message);
            }
            return true;
        }
        return base.HandleCommand(words);
    }
}
