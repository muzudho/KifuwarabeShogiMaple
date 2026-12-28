# Step06：実装する順番

最初は下の **Step06-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step06-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、資料への案内は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は出典一覧です。読む資料と節だけを案内し、課題の答えは抜き出しません。プロジェクトの `docs/References/` にある共通資料を開いて、指定された節を読んでから実装します。[参照先一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step06-01** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `RandomMovePolicy`
  受け取った局面を、方策が使うフィールドに保持する。

  **実装前に必ず読む：** [仕様](../docs/Step06-01-Spec.cs)

- [ ] **Step06-02** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `Candidates`
  現在の局面から合法手を集める。

  **実装前に必ず読む：** [仕様](../docs/Step06-02-Spec.cs)

- [ ] **Step06-03** [RandomMovePolicy.cs](src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs) — `ChooseMove`
  候補からランダムに選び、候補がなければ投了する。

  **実装前に必ず読む：** [仕様](../docs/Step06-03-Spec.cs)

- [ ] **Step06-04** [RandomMoveUsiProgram.cs](src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs) — `ChooseMove`
  現在の局面をランダム方策へ渡す。

  **実装前に必ず読む：** [仕様](../docs/Step06-04-Spec.cs)

- [ ] **Step06-05** [RandomMoveUsiProgram.cs](src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs) — `HandleCommand`
  positionを受け取り、それ以外はStep01の処理へ渡す。

  **実装前に必ず読む：** [仕様](../docs/Step06-05-Spec.cs)

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
