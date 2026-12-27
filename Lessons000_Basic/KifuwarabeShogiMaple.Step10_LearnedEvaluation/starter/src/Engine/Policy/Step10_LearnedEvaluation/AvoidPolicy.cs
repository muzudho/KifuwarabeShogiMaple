// Step10: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
using System.Text.Json;

// 対局中に使うモデルの読込と候補評価。学習・検証は Development/Research を参照。
internal sealed class AvoidPolicy
{
    public int Version { get; set; } = 1;
    public long Observations { get; set; }
    public Dictionary<string, double> Weights { get; set; } = new();

    public static AvoidPolicy Load(string path)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step10: Load を実装してください。");
    }

    public Dictionary<Move, double> Probabilities(Position position, IReadOnlyList<Move> moves)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step10: Probabilities を実装してください。");
    }

    public Dictionary<Move, int> Penalties(Position position, IReadOnlyList<Move> moves)
    {
        // TODO: 課題文・ヒントと、同じ名前の解答例を参照して実装します。
        throw new System.NotImplementedException("Step10: Penalties を実装してください。");
    }
}
