# Step05：実装する順番

最初は下の **Step05-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step05-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。実装ファイルには本体のTODOだけを置き、本文はヒント専用のコメントだけのC#ファイルに分けています。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step05-01** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Exists`
  空マスと駒を区別する。

- [ ] **Step05-02** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Square`
  配列の位置をUSIのマス表記に変換する。

- [ ] **Step05-03** [Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `ToUsi`
  指し手をUSIの文字列にする。

- [ ] **Step05-04** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Side`
  先手・後手を持ち駒配列の添字に変換する。

- [ ] **Step05-05** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `ReadPiece`
  駒の文字を駒の種類に変換する。

- [ ] **Step05-06** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Promoted`
  成る前の種類から成駒の種類を求める。

- [ ] **Step05-07** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Unpromoted`
  成駒を元の種類に戻す。

- [ ] **Step05-08** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `FarRank`
  手番側から見た、相手陣側からの段数を求める。

- [ ] **Step05-09** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `DeadRank`
  そこに置くと動けなくなる駒かを調べる。

- [ ] **Step05-10** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `Position`
  盤・持ち駒・手番を保持する。

- [ ] **Step05-11** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `BlackToMove`
  先手番かどうかを返す。

- [ ] **Step05-12** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadBoard`
  文字で表した盤をPieceの配列へ変換する。

- [ ] **Step05-13** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `Start`
  平手初期局面を作る。

- [ ] **Step05-14** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadSfen`
  盤・手番・持ち駒を読んで局面を作る。

- [ ] **Step05-15** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadCommandStart`
  startposとsfenを読み分け、続きの入力位置も返す。

- [ ] **Step05-16** [Position.TimeLimit.cs](src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs) — `CheckSearchTime`
  期限が設定されている場合の時間切れを確認する。

- [ ] **Step05-17** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PathClear`
  飛び道具の途中に駒がないかを調べる。

- [ ] **Step05-18** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `CanReach`
  駒の動きとPathClearを使い、移動先に届くかを調べる。

- [ ] **Step05-19** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PawnInFile`
  同じ筋に自分の歩があるかを調べる。

- [ ] **Step05-20** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Apply`
  １手進めた新しい局面を作る。

- [ ] **Step05-21** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `InCheck`
  玉が相手の駒に狙われているかを調べる。

- [ ] **Step05-22** [Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `LegalMoves`
  準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。

- [ ] **Step05-23** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `AllLegalMoves`
  合法手の一覧を外へ公開する。

- [ ] **Step05-24** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `After`
  １手進める処理を外へ公開する。

- [ ] **Step05-25** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ResearchInCheck`
  手番側の玉が王手されているかを外へ公開する。

- [ ] **Step05-26** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FindLegalMove`
  USI文字列に合う合法手を探す。

- [ ] **Step05-27** [Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FromCommand`
  入力された初期局面と指し手列から、現在の局面を作る。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
