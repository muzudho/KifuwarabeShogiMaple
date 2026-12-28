// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private static readonly int[] PieceValues = [0, 100, 300, 320, 450, 550, 800, 1000, 0, 550, 550, 550, 550, 1000, 1200];
    internal int ResearchEvaluation
    {
        get
        {
            // TODO[Step07-02]-[00]: ■ 実装：手番側の駒得評価を外へ公開する。
            // TODO[Step07-02]-[01]: ・ ヒント：Materialは評価する側をboolで受け取る。
            // TODO[Step07-02]-[02]: ・ ヒント：現在の手番blackから見た点数を返す。
            throw new System.NotImplementedException("Step07: ResearchEvaluation を実装してください。");
        }
    }

    // 子局面を評価せず、手の捕獲・成り情報だけで順序を決める。
    internal int ResearchOrderScore(Move move)
    {
        // TODO[Step07-03]-[00]: ■ 実装：捕獲する駒と成りの情報から、候補の並べ替え用の点数を求める。
        // TODO[Step07-03]-[01]: ・ ヒント：board[move.To]で取る駒の種類、move.Promoteで成りの有無を調べられる。
        // TODO[Step07-03]-[02]: ・ ヒント：捕獲する駒の価値と、成ることで増える価値を比べる。子局面を作る処理ではない。
        throw new System.NotImplementedException("Step07: ResearchOrderScore を実装してください。");
    }

    private int Material(bool own)
    {
        // TODO[Step07-01]-[00]: ■ 実装：指定した側から見た駒の損得を点数にする。
        // TODO[Step07-01]-[01]: ・ ヒント：PieceValuesに駒の点数があり、Sideで持ち駒配列の側を選べる。
        // TODO[Step07-01]-[02]: ・ ヒント：盤上と持ち駒について、自分の点を足し、相手の点を引く。
        throw new System.NotImplementedException("Step07: Material を実装してください。");
    }
}
