// Step01: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
internal class ResignUsiProgram
{
    protected virtual string Name => "Kifuwarabe Shogi Maple Resign";

    protected virtual string ChooseMove()
    {
        // 準備済み[Step01-02]：方策を差し替えるための取り次ぎ。（実装不要）
        return new ResignPolicy().ChooseMove();
    }

    public void Run()
    {
        // 準備済み[Step01-04]：標準入力を受け渡す共通の入力ループ。（実装不要）
        while (Console.ReadLine() is { } line)
        {
            var words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                continue;
            if (!HandleCommand(words))
                return;
            Console.Out.Flush();
        }
    }

    /// <summary>将棋GUIから届いた１コマンドを処理し、返事と、思考エンジンの動作を続けるかを決めます。</summary>
    /// <param name="words">
    ///     <pre>
    ///         GUIから届いた１行を、呼び出し側が空白類で分割して空要素を除いた配列。
    ///         要素数は１以上で、先頭がコマンド名です。
    ///
    ///         例：「usi」→ ["usi"]、「go mate」→ ["go", "mate"]。
    ///     </pre>
    /// </param>
    /// <returns>
    ///     <pre>
    ///         思考エンジンの動作を続ける場合は true、終了する場合は false を返します。
    ///         false を返すと、呼び出し側は次のコマンドを待たずに入力処理を終えます。
    ///         この段階で扱わないコマンドには true を返し、次のコマンドを待てるようにします。
    ///     </pre>
    /// </returns>
    /// <remarks>
    ///     <pre>
    ///         副作用：返事が必要なコマンドでは、GUIへ送る応答を標準出力へ書きます。
    ///         入力配列は書き換えません。
    ///         この段階で扱わないコマンドは、応答もエラー表示もせずに無視します。
    ///         未知・未対応であることを理由に例外を投げたり、終了したりしません。
    ///
    ///         詳細は <c>docs/References/USI.md</c>「U3 コマンドと応答」。
    ///     </pre>
    /// </remarks>
    protected virtual bool HandleCommand(string[] words)
    {
        // TODO[Step01-03]-[00]: ■ 実装：usi・isready・go・quitへの返事と、続行するかどうかを決める。
        // 実装要件：通常の go では、準備済みの ChooseMove() を呼び、指し手または投了の応答値を受け取ってください。
        // 実装要件：受け取った値に bestmove コマンド名を付け、USI仕様の書式で１行だけ標準出力へ送ってください。
        // 実装要件：この通信処理内で投了の応答値を決め打ちせず、Step01-01 の方策による判断を利用してください。
        // 実装要件：go mate は通常の指し手要求と区別し、USI仕様の詰将棋解答が未対応である応答を送ってください。
        throw new System.NotImplementedException("Step01: HandleCommand を実装してください。");
    }
}
