// Step01: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class ResignPolicy
{
    /// <summary>通信側へ投了を知らせるために、投了を表す応答値を返します。</summary>
    /// <returns>通信側へ渡す、USIの指し手・特殊な応答の値１つ。通信側がコマンド名を付けて送るので、ここでは空白や改行を付けません。</returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：状態を変更せず、標準出力にも書きません。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「方策と通信のインターフェース」。
    ///     </pre>
    /// </remarks>
    public virtual string ChooseMove()
    {
        // TODO[Step01-01]-[00]: ■ 実装：投了を表す文字列を返す。最初はこの１メソッドから。
        // 補足：返すのは、USIの指し手・特殊な応答として使う値１つだけです。
        // 補足：通信コマンド名・区切りの空白・改行は含めません。標準出力への送信は通信側の担当です。
        // 補足：値の表記は仕様参照先で確認してください。
        throw new System.NotImplementedException("Step01: ChooseMove を実装してください。");
    }
}
