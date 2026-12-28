// Step12: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
// USIの受信、コマンドの処理、応答を順に読み進めるための入口です。
internal static class UsiProtocol
{
    /// <summary>GUIから届く命令に従って、局面の設定・指し手の探索・応答を行い、対局を進めます。</summary>
    /// <remarks>
    ///     <pre>
    ///         副作用：GUIの命令を標準入力から読み、USI応答を標準出力へ書きます。
    ///         局面・設定・探索状態を更新します。
    ///         終了命令または入力の終わりで呼び出し元へ戻り、思考エンジンの動作を終えます。
    ///
    ///         詳細は <c>docs/References/USI.md</c>「U3 コマンドと応答」。
    ///     </pre>
    /// </remarks>
    public static void Run()
    {
        // TODO[Step12-01]-[00]: ■ 実装：これまでの機能を、USIの入力・オプション・探索開始につなぐ。
        throw new System.NotImplementedException("Step12: Run を実装してください。");
    }
}
