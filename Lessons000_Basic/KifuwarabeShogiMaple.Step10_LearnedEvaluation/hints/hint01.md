# Step10・Hint01：モデルのファイルを読む名前を知りたいなら

使える名前は `File.ReadAllText(...)`、`JsonSerializer.Deserialize<T>(...)`、`Dictionary<string, double>` です。JSONの機能は `System.Text.Json` にあります。

ファイルの場所には `Path.Combine(...)` と `AppContext.BaseDirectory` が使えます。起動したときの作業フォルダーと、実行ファイルの場所は同じとは限りません。

お手本のモデルを読む入口は `AvoidPolicy.Load(...)` です。

---

[ヒント一覧へ戻る](Step10-Hints.md) ・ [課題文](../Step10-Guide.md#実装すること) ・ [次のヒント](hint02.md)
