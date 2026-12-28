# Step01：実装する順番

最初は下の **Step01-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step01-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。実装ファイルには本体のTODOだけを置き、本文はヒント専用のコメントだけのC#ファイルに分けています。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step01-01** [ResignPolicy.cs](src/Engine/Policy/Step01_Resign/ResignPolicy.cs) — `ChooseMove`
  投了を表す文字列を返す。最初はこの１メソッドから。

- [ ] **Step01-02** [ResignUsiProgram.cs](src/Protocol/Step01_Resign/ResignUsiProgram.cs) — `ChooseMove`
  投了の方策に指し手を問い合わせる。

- [ ] **Step01-03** [ResignUsiProgram.cs](src/Protocol/Step01_Resign/ResignUsiProgram.cs) — `HandleCommand`
  usi・isready・go・quitへの返事と、続行するかどうかを決める。

- [ ] **Step01-04** [ResignUsiProgram.cs](src/Protocol/Step01_Resign/ResignUsiProgram.cs) — `Run`
  標準入力を１行ずつ読み、HandleCommandに渡す。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
