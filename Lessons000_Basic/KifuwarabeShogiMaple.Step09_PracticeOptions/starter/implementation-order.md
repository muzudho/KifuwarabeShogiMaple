# Step09：実装する順番

最初は下の **Step09-03** のファイルを開き、同じ番号の `TODO` を探してください。終わったら次の課題番号へ進みます。番号は維持しているため、準備済みになった番号は課題一覧から抜けています。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。この一覧に表示されている課題の順に進めてください。

タスク一覧では `TODO[Step09-01]-[00]` が実装、同じ項目番号の `[01]` が必読の仕様、`[02]` 以降が任意のヒントです。「説明」列を昇順にすると実装→仕様→ヒント→次の実装と並びます。項目を選んだら、コードを書く前に必ず仕様を開いてください。

本体は **■ 実装：**、資料への案内は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は出典一覧です。読む資料と節だけを案内し、課題の答えは抜き出しません。プロジェクトの `docs/References/` にある共通資料を開いて、指定された節を読んでから実装します。[参照先一覧](../docs/README.md)からも開けます。

タスク一覧のヒント行には困り事の見出しだけが出ます。ダブルクリックすると、対応するヒント専用ファイルが開きます。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときだけ展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md) からも開けます。

前段階の必要な部品は完成済みという前提です。`Program.cs` や段階別の `Entry.cs`、型・定数・フィールドの宣言は準備済みです。

課題は将棋の盤・駒・合法手・評価・指し手選択とUSIの対局処理を対象にします。段階を切り替えるための取り次ぎ、単純なデータ受け渡し、起動・表示・ファイル入出力などの共通用具は実装済みで配布します。

## 上から順に進める

- [ ] **Step09-03** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `ExchangePieceRank`
  駒の交換を比べるための順位を決める。

  **実装前に必ず読む：** [仕様](../docs/Step09-03-Spec.cs)

- [ ] **Step09-04** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `Prefer`
  条件に合う候補を優先する。候補を全部なくさない。

  **実装前に必ず読む：** [仕様](../docs/Step09-04-Spec.cs)

- [ ] **Step09-05** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsQuietCornerLanceMove`
  取る手ではない端の香車の移動を見分ける。

  **実装前に必ず読む：** [仕様](../docs/Step09-05-Spec.cs)

- [ ] **Step09-06** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CentralPawnsAdvanced`
  中央付近の歩が進んだ数を調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-06-Spec.cs)

- [ ] **Step09-07** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsInitialCentralPawnPush`
  初期位置付近の歩を突く手を見分ける。

  **実装前に必ず読む：** [仕様](../docs/Step09-07-Spec.cs)

- [ ] **Step09-08** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CanCaptureImmediately`
  移動先の駒を次の１手で合法に取れるかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-08-Spec.cs)

- [ ] **Step09-09** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `KnightHasUsefulUnpromotedAttack`
  桂馬を成らずに残す意味があるかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-09-Spec.cs)

- [ ] **Step09-10** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `FilterPromotionChoices`
  同じ移動先で、成る手・成らない手を比べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-10-Spec.cs)

- [ ] **Step09-11** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsLosingCapture`
  取り返されると損になる交換かを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-11-Spec.cs)

- [ ] **Step09-12** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `AllowsImmediateMajorCapture`
  １手進めた後に大駒を取られるかを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-12-Spec.cs)

- [ ] **Step09-13** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsProtectedPawnExchange`
  歩を取られても安全に取り返せる交換かを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-13-Spec.cs)

- [ ] **Step09-14** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsImmediateMate`
  １手で詰む候補かを調べる。

  **実装前に必ず読む：** [仕様](../docs/Step09-14-Spec.cs)

- [ ] **Step09-15** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `BeginnerCandidates`
  ここまでの判定と設定を組み合わせて候補を絞る。

  **実装前に必ず読む：** [仕様](../docs/Step09-15-Spec.cs)

- [ ] **Step09-16** [BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `PracticeCandidates`
  即詰みの確認を先に行うかを含めて方策をまとめる。

  **実装前に必ず読む：** [仕様](../docs/Step09-16-Spec.cs)

## 準備済み（課題ではありません）

番号は履歴のために残しています。ここを実装する必要はありません。

- Step09-01：`BeginnerStrategies.cs` / `Enabled` — 設定が選ばれているかを確認する共通処理。
- Step09-02：`BeginnerStrategies.cs` / `All` — 練習用オプションをまとめる既定設定。

## 確認するタイミング

１つ書いたらビルドして、書き間違いや型のエラーを確認します。途中は、まだ書いていないメソッドを呼ぶと `NotImplementedException` で止まります。１つ書くたびにプログラム全体が動くという意味ではありません。

この一覧が終わったら、この段階のREADMEにある実行と動作確認へ進みます。道具の名前を忘れたら [ヒント一覧](../hints/README.md)、作る動作を確認したいときは [問題文](../exercises/README.md) を開いてください。
