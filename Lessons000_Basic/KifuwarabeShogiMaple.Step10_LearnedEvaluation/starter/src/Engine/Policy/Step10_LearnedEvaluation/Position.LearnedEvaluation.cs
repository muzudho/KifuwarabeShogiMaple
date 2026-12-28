// Step10: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal sealed partial class Position
{
    public static AvoidPolicy? Policy { get; set; }

    public string[] PolicyFeatures(Move move)
    {
        // TODO[Step10-01]-[00]: ■ 実装：局面と指し手から、モデルで使う特徴の名前を取り出す。
        // TODO[Step10-01]-[01]: ・ ヒント：MoveのFrom・To・Drop・Promoteと、盤上の駒から特徴を取り出せる。
        // TODO[Step10-01]-[02]: ・ ヒント：後手では向きを反転してそろえる。特徴名はモデルのWeightsのキーと一致させる。
        throw new System.NotImplementedException("Step10: PolicyFeatures を実装してください。");
    }
}
