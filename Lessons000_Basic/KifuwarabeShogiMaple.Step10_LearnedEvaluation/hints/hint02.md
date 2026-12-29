# Step10・Hint02：候補の重みを集計したいなら

お手本には `PolicyFeatures(...)`、`Probabilities(...)`、`Penalties(...)` という名前があります。特徴の取得、確率、減点の計算を分けた部品です。

辞書にない特徴の重みはどう扱うか、値が有限な数か、対応するモデルのバージョンかも確認します。

使える標準の道具には `GetValueOrDefault(...)`、`Sum(...)`、`double.IsFinite(...)` があります。

---

[ヒント一覧へ戻る](Step10-Hints.md) ・ [課題文](../Step10-Guide.md#実装すること) ・ [前のヒント](hint01.md) ・ [次のヒント](hint03.md)
