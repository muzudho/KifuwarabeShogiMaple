# Step02：実装する順番

最初は下の **Step02-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step02-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。実装ファイルには本体のTODOだけを置き、本文はヒント専用のコメントだけのC#ファイルに分けています。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step02-01** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Board`
  81マスを空の状態で用意する。

- [ ] **Step02-02** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Index`
  筋と段を配列の位置に変換する。

- [ ] **Step02-03** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `this[...].get`
  Indexを使ってマスの内容を読む。

- [ ] **Step02-04** [Board.cs](src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `this[...].set`
  Indexを使ってマスの内容を書き換える。

- [ ] **Step02-05** [BoardText.cs](src/Development/Examples/BoardText.cs) — `Print`
  できあがった盤の81マスを文字で表示する。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
