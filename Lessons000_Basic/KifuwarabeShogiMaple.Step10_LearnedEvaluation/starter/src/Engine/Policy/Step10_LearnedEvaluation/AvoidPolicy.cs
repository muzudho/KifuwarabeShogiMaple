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
        // TODO[Step10-02]-[00]: ■ 実装：モデルファイルを読み、形式と数値を確認する。
        // TODO[Step10-02]-[01]: ・ ヒント：File.ReadAllTextでJSONを読み、JsonSerializer.Deserializeでモデルへ変換できる。
        // TODO[Step10-02]-[02]: ・ ヒント：Version・Weightsの有無と、重みが有限値かを確認する。
        throw new System.NotImplementedException("Step10: Load を実装してください。");
    }

    public Dictionary<Move, double> Probabilities(Position position, IReadOnlyList<Move> moves)
    {
        // TODO[Step10-03]-[00]: ■ 実装：特徴の重みから候補ごとの確率を求める。
        // TODO[Step10-03]-[01]: ・ ヒント：PolicyFeaturesの各名前に対応する重みを、候補ごとに合計する。
        // TODO[Step10-03]-[02]: ・ ヒント：Math.Expの前に最大値を引き、最後に全候補の合計で割る。候補０個も処理する。
        throw new System.NotImplementedException("Step10: Probabilities を実装してください。");
    }

    public Dictionary<Move, int> Penalties(Position position, IReadOnlyList<Move> moves)
    {
        // TODO[Step10-04]-[00]: ■ 実装：確率を候補の減点へ変換する。
        // TODO[Step10-04]-[01]: ・ ヒント：Probabilitiesで得た確率を、最も高い確率と比べられる。
        // TODO[Step10-04]-[02]: ・ ヒント：Math.LogとMath.Roundを使う。０の対数や、減点が大きくなりすぎる場合を避ける。
        throw new System.NotImplementedException("Step10: Penalties を実装してください。");
    }
}
