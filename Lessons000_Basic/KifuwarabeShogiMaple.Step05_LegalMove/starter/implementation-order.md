# Step05：実装する順番

最初は下の **Step05-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step05-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、資料への案内は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は出典一覧です。読む資料と節だけを案内し、課題の答えは抜き出しません。プロジェクトの `docs/References/` にある共通資料を開いて、指定された節を読んでから実装します。[参照先一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step05-01** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Exists`
  空マスと駒を区別する。

  **実装前に必ず読む：** [仕様](../docs/Step05-01-Spec.cs)

- [ ] **Step05-02** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Square`
  配列の位置をUSIのマス表記に変換する。

  **実装前に必ず読む：** [仕様](../docs/Step05-02-Spec.cs)

- [ ] **Step05-03** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `ToUsi`
  指し手をUSIの文字列にする。

  **実装前に必ず読む：** [仕様](../docs/Step05-03-Spec.cs)

- [ ] **Step05-04** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Side`
  先手・後手を持ち駒配列の添字に変換する。

  **実装前に必ず読む：** [仕様](../docs/Step05-04-Spec.cs)

- [ ] **Step05-05** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `ReadPiece`
  駒の文字を駒の種類に変換する。

  **実装前に必ず読む：** [仕様](../docs/Step05-05-Spec.cs)

- [ ] **Step05-06** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Promoted`
  成る前の種類から成駒の種類を求める。

  **実装前に必ず読む：** [仕様](../docs/Step05-06-Spec.cs)

- [ ] **Step05-07** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Unpromoted`
  成駒を元の種類に戻す。

  **実装前に必ず読む：** [仕様](../docs/Step05-07-Spec.cs)

- [ ] **Step05-08** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `FarRank`
  手番側から見た、相手陣側からの段数を求める。

  **実装前に必ず読む：** [仕様](../docs/Step05-08-Spec.cs)

- [ ] **Step05-09** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `DeadRank`
  そこに置くと動けなくなる駒かを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step05-09-Spec.cs)

- [ ] **Step05-10** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `Position`
  盤・持ち駒・手番を保持する。

  **実装前に必ず読む：** [仕様](../docs/Step05-10-Spec.cs)

- [ ] **Step05-11** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `BlackToMove`
  先手番かどうかを返す。

  **実装前に必ず読む：** [仕様](../docs/Step05-11-Spec.cs)

- [ ] **Step05-12** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadBoard`
  文字で表した盤をPieceの配列へ変換する。

  **実装前に必ず読む：** [仕様](../docs/Step05-12-Spec.cs)

- [ ] **Step05-13** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `Start`
  平手初期局面を作る。

  **実装前に必ず読む：** [仕様](../docs/Step05-13-Spec.cs)

- [ ] **Step05-14** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadSfen`
  盤・手番・持ち駒を読んで局面を作る。

  **実装前に必ず読む：** [仕様](../docs/Step05-14-Spec.cs)

- [ ] **Step05-15** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadCommandStart`
  startposとsfenを読み分け、続きの入力位置も返す。

  **実装前に必ず読む：** [仕様](../docs/Step05-15-Spec.cs)

- [ ] **Step05-16** [Position.TimeLimit.cs](src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs) — `CheckSearchTime`
  期限が設定されている場合の時間切れを確認する。

  **実装前に必ず読む：** [仕様](../docs/Step05-16-Spec.cs)

- [ ] **Step05-17** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PathClear`
  飛び道具の途中に駒がないかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step05-17-Spec.cs)

- [ ] **Step05-18** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `CanReach`
  駒の動きとPathClearを使い、移動先に届くかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step05-18-Spec.cs)

- [ ] **Step05-19** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PawnInFile`
  同じ筋に自分の歩があるかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step05-19-Spec.cs)

- [ ] **Step05-20** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Apply`
  １手進めた新しい局面を作る。

  **実装前に必ず読む：** [仕様](../docs/Step05-20-Spec.cs)

- [ ] **Step05-21** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `InCheck`
  玉が相手の駒に狙われているかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step05-21-Spec.cs)

- [ ] **Step05-22** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `LegalMoves`
  準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。

  **実装前に必ず読む：** [仕様](../docs/Step05-22-Spec.cs)

- [ ] **Step05-23** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `AllLegalMoves`
  合法手の一覧を外へ公開する。

  **実装前に必ず読む：** [仕様](../docs/Step05-23-Spec.cs)

- [ ] **Step05-24** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `After`
  １手進める処理を外へ公開する。

  **実装前に必ず読む：** [仕様](../docs/Step05-24-Spec.cs)

- [ ] **Step05-25** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ResearchInCheck`
  手番側の玉が王手されているかを外へ公開する。

  **実装前に必ず読む：** [仕様](../docs/Step05-25-Spec.cs)

- [ ] **Step05-26** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FindLegalMove`
  USI文字列に合う合法手を探す。

  **実装前に必ず読む：** [仕様](../docs/Step05-26-Spec.cs)

- [ ] **Step05-27** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FromCommand`
  入力された初期局面と指し手列から、現在の局面を作る。

  **実装前に必ず読む：** [仕様](../docs/Step05-27-Spec.cs)

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
