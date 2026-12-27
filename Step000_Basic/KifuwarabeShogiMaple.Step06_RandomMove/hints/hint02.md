# Step06・Hint02：投了する方策へ上乗せしたいなら

継承の道具は `: 基底クラス名`、`virtual`、`override`、`base` です。

お手本では `ResignPolicy` の `ChooseMove()` を、`RandomMovePolicy` が上書きしています。合法手がないときには土台の投了を使えます。

名前を同じにすることより、「局面を扱う土台」と「どの手を選ぶかの方針」を分けることを意識してください。

---

[ヒント一覧へ戻る](README.md) ・ [課題文](../exercises/README.md) ・ [前のヒント](hint01.md) ・ [次のヒント](hint03.md)
