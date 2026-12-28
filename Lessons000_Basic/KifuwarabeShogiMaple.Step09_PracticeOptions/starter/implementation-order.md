# Step09：実装する順番

最初は下の **Step09-01** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の番号へ進みます。番号はこの段階の中での実装順で、ファイルやメソッドを改名する必要はありません。

タスク一覧では `TODO[Step09-01]-[00]` が本体、同じ項目番号の `[01]` 以降がヒントです。「説明」列を昇順にすると本体→ヒント→次の本体と並びます。実装ファイルには本体のTODOだけを置き、本文はヒント専用のコメントだけのC#ファイルに分けています。

本体は **■ 実装：**、ヒントは **・ ヒント：** が目印です。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

## 上から順に進める

- [ ] **Step09-01** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `Enabled`
  練習用の方策が有効かを調べる。

- [ ] **Step09-02** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `All`
  まとめて使う設定を作る。

- [ ] **Step09-03** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `ExchangePieceRank`
  駒の交換を比べるための順位を決める。

- [ ] **Step09-04** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `Prefer`
  条件に合う候補を優先する。候補を全部なくさない。

- [ ] **Step09-05** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsQuietCornerLanceMove`
  取る手ではない端の香車の移動を見分ける。

- [ ] **Step09-06** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CentralPawnsAdvanced`
  中央付近の歩が進んだ数を調べる。

- [ ] **Step09-07** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsInitialCentralPawnPush`
  初期位置付近の歩を突く手を見分ける。

- [ ] **Step09-08** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CanCaptureImmediately`
  移動先の駒を次の１手で合法に取れるかを調べる。

- [ ] **Step09-09** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `KnightHasUsefulUnpromotedAttack`
  桂馬を成らずに残す意味があるかを調べる。

- [ ] **Step09-10** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `FilterPromotionChoices`
  同じ移動先で、成る手・成らない手を比べる。

- [ ] **Step09-11** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsLosingCapture`
  取り返されると損になる交換かを調べる。

- [ ] **Step09-12** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `AllowsImmediateMajorCapture`
  １手進めた後に大駒を取られるかを調べる。

- [ ] **Step09-13** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsProtectedPawnExchange`
  歩を取られても安全に取り返せる交換かを調べる。

- [ ] **Step09-14** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsImmediateMate`
  １手で詰む候補かを調べる。

- [ ] **Step09-15** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `BeginnerCandidates`
  ここまでの判定と設定を組み合わせて候補を絞る。

- [ ] **Step09-16** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `PracticeCandidates`
  即詰みの確認を先に行うかを含めて方策をまとめる。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
