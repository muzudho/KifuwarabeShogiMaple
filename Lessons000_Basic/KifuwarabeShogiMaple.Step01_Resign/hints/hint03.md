# Step01・Hint03：１行をコマンドと引数に分けたいなら

使える名前は `string.Split()` と `StringSplitOptions.RemoveEmptyEntries` です。

`Split` は文字列を区切って `string[]` にします。区切り文字を空白文字類としたい場合は、`(char[]?)null` を渡せるオーバーロードがあります。`RemoveEmptyEntries` は連続した空白などで生じる空の要素を取り除きます。

配列の要素数は `Length`、最初の要素は添字 `[0]` で取り出します。要素が０個の可能性を先に考えてください。

例えば `go mate` なら「先頭の語」と「その次の語」を区別できれば十分です。まだ盤面の読み取りは必要ありません。

---

[ヒント一覧へ戻る](Step01-Hints.md) ・ [課題文](../Step01-Guide.md#実装すること) ・ [前のヒント](hint02.md) ・ [次のヒント](hint04.md)
