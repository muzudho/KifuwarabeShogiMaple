// Step06: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class RandomMoveUsiProgram : ResignUsiProgram
{
    protected Position position = Position.Start();
    protected override string Name => "Kifuwarabe Shogi Maple RandomMove";

    protected override string ChooseMove()
    {
        // 準備済み[Step06-04]：通信からランダム方策への取り次ぎ。（実装不要）
        return new RandomMovePolicy(position).ChooseMove();
    }

    /// <summary>GUIの局面指定や新しい対局の通知を受けて、次の１手を考える局面を更新します。</summary>
    /// <param name="words">
    ///     <pre>
    ///         空白類で分割済みの１コマンド。
    ///         要素数は１以上。
    ///
    ///         例：["position", "startpos", "moves", "7g7f"]。
    ///     </pre>
    /// </param>
    /// <returns>
    ///     <pre>
    ///         思考エンジンの動作を続ける場合は true、終了する場合は false を返します。
    ///         false を返すと、呼び出し側は次のコマンドを待たずに入力処理を終えます。
    ///     </pre>
    /// </returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：次の思考に使う局面を更新・初期化します。
    ///         必要な応答や入力エラーは標準出力へ書いてGUIに伝えます。
    ///
    ///         詳細は <c>docs/References/MapleEngine.md</c>「候補を選ぶ方策」。
    ///     </pre>
    /// </remarks>
    protected override bool HandleCommand(string[] words)
    {
        // TODO[Step06-05]-[00]: ■ 実装：positionを受け取り、それ以外はStep01の処理へ渡す。
        throw new System.NotImplementedException("Step06: HandleCommand を実装してください。");
    }
}
