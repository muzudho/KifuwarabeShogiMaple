# Step11：実装する順番

最初は下の **Step11-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step11-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、資料への案内は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は出典一覧です。読む資料と節だけを案内し、課題の答えは抜き出しません。プロジェクトの `docs/References/` にある共通資料を開いて、指定された節を読んでから実装します。[参照先一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step11-01** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `PerpetualCheckLossMoves`
  履歴を使い、連続王手の反則につながる候補を調べる。

  **実装前に必ず読む：** [仕様](../docs/Step11-01-Spec.cs)

- [ ] **Step11-02** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `RootMoves`
  反則を避ける設定に応じ、探索する最初の候補を決める。

  **実装前に必ず読む：** [仕様](../docs/Step11-02-Spec.cs)

- [ ] **Step11-03** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `ReviewBishopExchange`
  角交換と取り返しまで比べ直す処理を用意する。

  **実装前に必ず読む：** [仕様](../docs/Step11-03-Spec.cs)

- [ ] **Step11-04** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `BestMove`
  時間管理・評価・履歴・候補の比較をまとめ、指し手を選ぶ。長いのでお手本のまとまりごとに進める。

  **実装前に必ず読む：** [仕様](../docs/Step11-04-Spec.cs)

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
