# Step11・Hint01：探索を呼ぶ部品名を知りたいなら

お手本には `Position.BestMove()`、`After(...)`、`AllLegalMoves()` があります。一手を選ぶ、指した後の局面を得る、合法手を出すための部品です。

結果の情報には `LastDepth`、`LastNodes`、`LastScore`、`LastTimedOut` があります。

今回自分で作る探索まで既存の `BestMove()` を呼ぶだけにする必要はありません。内部の書き方ではなく、課題で決めた動作と表示を合わせます。

---

[ヒント一覧へ戻る](Step11-Hints.md) ・ [課題文](../Step11-Guide.md#実装すること) ・ [次のヒント](hint02.md)
