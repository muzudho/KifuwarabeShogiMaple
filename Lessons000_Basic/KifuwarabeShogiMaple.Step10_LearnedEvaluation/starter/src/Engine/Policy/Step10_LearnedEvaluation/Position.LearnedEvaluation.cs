// Step10: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public static AvoidPolicy? Policy { get; set; }

    /// <summary>モデルで指し手を評価するために、局面と指し手を特徴名へ変換します。</summary>
    /// <param name="move">現在の局面で合法な指し手。</param>
    /// <returns>モデルの重みを調べるときに使う特徴名の配列。モデル内のキーと同じ形式で返します。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「モデル形式と候補の確率」。
    ///     </pre>
    /// </remarks>
    public string[] PolicyFeatures(Move move)
    {
        // TODO[Step10-01]-[00]: ■ 実装：局面と指し手から、モデルで使う特徴の名前を取り出す。
        throw new System.NotImplementedException("Step10: PolicyFeatures を実装してください。");
    }
}
