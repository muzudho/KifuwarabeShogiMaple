# Step05・Hint02：着手の一覧を扱う道具を知りたいなら

C#側で使える道具は `IEnumerable<T>`、`List<T>`、`foreach`、`ToArray()` です。

少しずつ候補を追加するなら `List<T>.Add(...)`、作った候補を１つずつ使うなら `foreach` が使えます。`ToArray()` は列挙した結果を配列へ固定したいときの道具です。

生成する処理と文字で表示する処理を分ければ、次の段階は一覧から１手を選ぶ方に集中できます。

---

[ヒント一覧へ戻る](README.md) ・ [課題文](../exercises/README.md) ・ [前のヒント](hint01.md) ・ [次のヒント](hint03.md)
