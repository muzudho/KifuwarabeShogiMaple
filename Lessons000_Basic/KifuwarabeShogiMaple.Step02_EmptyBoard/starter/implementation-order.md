# Step02：実装する順番

最初は下の **Step02-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step02-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、資料への案内は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は出典一覧です。読む資料と節だけを案内し、課題の答えは抜き出しません。プロジェクトの `docs/References/` にある共通資料を開いて、指定された節を読んでから実装します。[参照先一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step02-01** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Board`
  81マスを空の状態で用意する。

  **実装前に必ず読む：** [仕様](../docs/Step02-01-Spec.cs)

- [ ] **Step02-02** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Index`
  筋と段を配列の位置に変換する。

  **実装前に必ず読む：** [仕様](../docs/Step02-02-Spec.cs)

- [ ] **Step02-03** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `this[...].get`
  Indexを使ってマスの内容を読む。

  **実装前に必ず読む：** [仕様](../docs/Step02-03-Spec.cs)

- [ ] **Step02-04** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `this[...].set`
  Indexを使ってマスの内容を書き換える。

  **実装前に必ず読む：** [仕様](../docs/Step02-04-Spec.cs)

- [ ] **Step02-05** [BoardText.cs](src/Development/Examples/BoardText.cs) — `Print`
  できあがった盤の81マスを文字で表示する。

  **実装前に必ず読む：** [仕様](../docs/Step02-05-Spec.cs)

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
