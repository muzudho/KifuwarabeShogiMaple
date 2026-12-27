// Step07: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    private static readonly int[] PieceValues = [0, 100, 300, 320, 450, 550, 800, 1000, 0, 550, 550, 550, 550, 1000, 1200];
    internal int ResearchEvaluation
    {
        get
        {
            // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
            throw new System.NotImplementedException("Step07: ResearchEvaluation を実装してください。");
        }
    }

    // 子局面を評価せず、手の捕獲・成り情報だけで順序を決める。
    internal int ResearchOrderScore(Move move)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step07: ResearchOrderScore を実装してください。");
    }

    private int Material(bool own)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step07: Material を実装してください。");
    }
}
