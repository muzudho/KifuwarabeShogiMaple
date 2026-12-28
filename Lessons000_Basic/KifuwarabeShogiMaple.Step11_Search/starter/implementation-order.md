# Step11：実装する順番

最初は下の **Step11-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step11-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。実装ファイルには本体のTODOだけを置き、本文はヒント専用のコメントだけのC#ファイルに分けています。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step11-01** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `PerpetualCheckLossMoves`
  履歴を使い、連続王手の反則につながる候補を調べる。

- [ ] **Step11-02** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `RootMoves`
  反則を避ける設定に応じ、探索する最初の候補を決める。

- [ ] **Step11-03** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `ReviewBishopExchange`
  角交換と取り返しまで比べ直す処理を用意する。

- [ ] **Step11-04** [Position.Search.cs](src/Engine/Policy/Step11_Search/Position.Search.cs) — `BestMove`
  時間管理・評価・履歴・候補の比較をまとめ、指し手を選ぶ。長いのでお手本のまとまりごとに進める。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
