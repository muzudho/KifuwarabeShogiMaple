// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMovePolicy : ResignPolicy
{
    protected readonly Position position;
    public RandomMovePolicy(Position position)
    {
        // TODO[Step06-01]-[00]: ■ 実装：受け取った局面を、方策が使うフィールドに保持する。
        // TODO[Step06-01]-[01]: ・ ヒント：コンストラクターのpositionは、今回使う局面。フィールドも同名で宣言済み。
        // TODO[Step06-01]-[02]: ・ ヒント：this.positionのように書くと、引数とフィールドを区別できる。
        throw new System.NotImplementedException("Step06: RandomMovePolicy を実装してください。");
    }

    protected virtual IEnumerable<Move> Candidates()
    {
        // TODO[Step06-02]-[00]: ■ 実装：現在の局面から合法手を集める。
        // TODO[Step06-02]-[01]: ・ ヒント：Position.AllLegalMoves()が合法手を列挙する。
        // TODO[Step06-02]-[02]: ・ ヒント：positionから得た列挙結果を返す。ここではまだランダムに選ばない。
        throw new System.NotImplementedException("Step06: Candidates を実装してください。");
    }

    public override string ChooseMove()
    {
        // TODO[Step06-03]-[00]: ■ 実装：候補からランダムに選び、候補がなければ投了する。
        // TODO[Step06-03]-[01]: ・ ヒント：Candidates().ToArray()で候補数と添字を使えるようになる。
        // TODO[Step06-03]-[02]: ・ ヒント：空ならbase.ChooseMove()。それ以外はRandom.Shared.Nextで添字を選び、ToUsi()で返す。
        throw new System.NotImplementedException("Step06: ChooseMove を実装してください。");
    }
}
