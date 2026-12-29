# Step04・Hint01：SFENを１文字ずつ読む道具を知りたいなら

使える名前は `string.Split('/')`、`foreach`、`char`、`FormatException` です。

まず `/` で段に分け、１段ずつ記号を読みます。段の数と、展開した後のマス数は別々に確認します。

不正な配置だと伝えるには `throw new FormatException(...)` が使えます。空の盤の作成と表示は前の段階の部品を利用できます。

---

[ヒント一覧へ戻る](Step04-Hints.md) ・ [課題文](../Step04-Guide.md#実装すること) ・ [次のヒント](hint02.md)
