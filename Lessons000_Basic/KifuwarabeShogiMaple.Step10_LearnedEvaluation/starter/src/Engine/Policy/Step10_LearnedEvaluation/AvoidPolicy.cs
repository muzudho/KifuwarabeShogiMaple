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
        // 準備済み[Step10-02]：モデルを読むファイル入出力と形式検査。（実装不要）
        var model = JsonSerializer.Deserialize<AvoidPolicy>(File.ReadAllText(path)) ?? throw new FormatException("Empty policy");
        if (model.Version != 1 || model.Weights is null || model.Weights.Values.Any(v => !double.IsFinite(v)))
            throw new FormatException("Invalid policy");
        return model;
    }

    /// <summary>候補をモデルで比べるために、特徴の重みから各指し手の確率を求めます。</summary>
    /// <param name="position">特徴を調べる現在局面。</param>
    /// <param name="moves">重複のない合法手の一覧。</param>
    /// <returns>各指し手に確率を対応付けた辞書。次の減点計算がこの確率を使います。候補なしなら空、候補があれば確率の合計は1です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「モデル形式と候補の確率」。
    ///     </pre>
    /// </remarks>
    public Dictionary<Move, double> Probabilities(Position position, IReadOnlyList<Move> moves)
    {
        // TODO[Step10-03]-[00]: ■ 実装：特徴の重みから候補ごとの確率を求める。
        throw new System.NotImplementedException("Step10: Probabilities を実装してください。");
    }

    /// <summary>探索の点数へモデルの好みを反映するために、確率を各指し手の減点へ変換します。</summary>
    /// <param name="position">特徴を調べる現在局面。</param>
    /// <param name="moves">重複のない合法手の一覧。</param>
    /// <returns>各指し手に減点を対応付けた辞書。探索側が候補の点数へ加えます。最有力候補は0、候補なしなら空です。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「モデル形式と候補の確率」。
    ///     </pre>
    /// </remarks>
    public Dictionary<Move, int> Penalties(Position position, IReadOnlyList<Move> moves)
    {
        // TODO[Step10-04]-[00]: ■ 実装：確率を候補の減点へ変換する。
        throw new System.NotImplementedException("Step10: Penalties を実装してください。");
    }
}
