# Step06・Hint03：USI通信を再利用したいなら

通信は入力を受け取る係、方策は一手を選ぶ係にします。方策が１手を返し、通信側が `bestmove` の返事を作る形なら、選び方だけを替えられます。

お手本の通信の入口名は `ResignUsiProgram` と `RandomMoveUsiProgram` です。

`position` は現在の局面を設定し、`usinewgame` は新しい対局へ初期化します。以前の局面を覚えたままにしないようにしてください。

---

[ヒント一覧へ戻る](Step06-Hints.md) ・ [課題文](../Step06-Guide.md#実装すること) ・ [前のヒント](hint02.md) ・ [次のヒント](hint04.md)
