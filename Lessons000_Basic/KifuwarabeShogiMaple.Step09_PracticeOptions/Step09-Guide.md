# Step09：初歩的な方針で候補を絞る

駒得だけでは表しにくい、「こう指してほしい」という好みを加えてみましょう。香車をむやみに動かさない、ただ取りを避ける、といった小さな判断を作ります。

このステップでは、指し手を調べる条件を組み合わせて、合法手の候補を絞ります。好みを優先しても、指せる手を全部なくさないことや、王手への応手を残すことが大切です。

完成すると、設定に応じて残る候補の違いを確認できます。設定の用意や表示は準備済みなので、将棋の判断に取り組めます。

このステップは、このGuideの上から順に進めてください。

1. [事前準備](#事前準備)
2. [タスク一覧を開いて始める](#タスク一覧を開いて始める)
3. [実装すること](#実装すること)・[実装する順番](#実装する順番)
4. [実装後の判定](#実装後の判定)

## 事前準備

**すでにこのStepをデプロイ済みなら、次の「タスク一覧を開いて始める」へ進みます。**

初めてこのStepに取り組むときは、デプロイと判定に使う設定ファイルを用意し、次のコマンドで配置を確認します。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 9
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 9 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step09プロジェクトの **Step09-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 9 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 9 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step09-`** と入力します。
4. 最初の **Step09-03** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 隅の香車をむやみに動かさない、序盤は中央寄りの歩を進める、ただ取りされる手を避ける、駒取りや成りを選ぶなどの条件を整理する。
2. 準備済みのOn/Off設定に従い、指し手の選び方を変える。候補は元の合法手の部分集合とし、合法手があるのに候補を空にしない。
3. 王手中の応手を序盤の好みで消さない。成る・成らないは同じ移動の選択として比べる。
4. 準備済みの表示を使い、合法手数・候補数・残した手から選択結果を確認する。

使う土台：Step05と駒の点数を利用する。条件の正確な取り決めは実装前に文章で書き、後から解答例と比較する。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step09-03** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `ExchangePieceRank`
  駒の交換を比べるための順位を決める。

  **実装前に必ず読む：** [仕様参照](docs/Step09-03-Spec.cs)

- [ ] **Step09-04** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `Prefer`
  条件に合う候補を優先する。候補を全部なくさない。

  **実装前に必ず読む：** [仕様参照](docs/Step09-04-Spec.cs)

- [ ] **Step09-05** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsQuietCornerLanceMove`
  取る手ではない端の香車の移動を見分ける。

  **実装前に必ず読む：** [仕様参照](docs/Step09-05-Spec.cs)

- [ ] **Step09-06** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CentralPawnsAdvanced`
  中央付近の歩が進んだ数を調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-06-Spec.cs)

- [ ] **Step09-07** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsInitialCentralPawnPush`
  初期位置付近の歩を突く手を見分ける。

  **実装前に必ず読む：** [仕様参照](docs/Step09-07-Spec.cs)

- [ ] **Step09-08** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `CanCaptureImmediately`
  移動先の駒を次の１手で合法に取れるかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-08-Spec.cs)

- [ ] **Step09-09** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `KnightHasUsefulUnpromotedAttack`
  桂馬を成らずに残す意味があるかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-09-Spec.cs)

- [ ] **Step09-10** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `FilterPromotionChoices`
  同じ移動先で、成る手・成らない手を比べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-10-Spec.cs)

- [ ] **Step09-11** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsLosingCapture`
  取り返されると損になる交換かを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-11-Spec.cs)

- [ ] **Step09-12** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `AllowsImmediateMajorCapture`
  １手進めた後に大駒を取られるかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-12-Spec.cs)

- [ ] **Step09-13** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsProtectedPawnExchange`
  歩を取られても安全に取り返せる交換かを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-13-Spec.cs)

- [ ] **Step09-14** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `IsImmediateMate`
  １手で詰む候補かを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-14-Spec.cs)

- [ ] **Step09-15** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `BeginnerCandidates`
  ここまでの判定と設定を組み合わせて候補を絞る。

  **実装前に必ず読む：** [仕様参照](docs/Step09-15-Spec.cs)

- [ ] **Step09-16** [BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) — `PracticeCandidates`
  即詰みの確認を先に行うかを含めて方策をまとめる。

  **実装前に必ず読む：** [仕様参照](docs/Step09-16-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step09-01：`Enabled` — 設定が選ばれているかを確認する共通処理。
- Step09-02：`All` — 練習用オプションをまとめる既定設定。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 9
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step09: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step09: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step09: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- 平手開始局面では全合法手が30手、候補が1〜29手になり、隅の香車の静かな移動を含まないこと。
- 方針をすべてOffにすると全合法手が残ること。安全そうな手がない局面でも最後の候補を消さないこと。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step09-Specifications.md)
- [ヒント一覧](hints/Step09-Hints.md)
- [項目別ヒント](hints/tasks/Step09-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs](starter/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs)

- `bool Enabled (getter)`
- `BeginnerMoveOptions All (getter)`
- `internal bool IsImmediateMate(Move move);`
- `internal Move[] PracticeCandidates(Move[] legal, BeginnerMoveOptions options, bool immediateMateFirstPass);`
- `internal Move[] BeginnerCandidates(Move[] legal, BeginnerMoveOptions options);`
- `private bool AllowsImmediateMajorCapture(Move move);`
- `private bool IsProtectedPawnExchange(Move move);`
- `private bool IsLosingCapture(Move move);`
- `private static int ExchangePieceRank(PieceKind kind);`
- `private Move[] FilterPromotionChoices(Move[] legal);`
- `private bool KnightHasUsefulUnpromotedAttack(Move move);`
- `private static Move[] Prefer(Move[] candidates, Func<Move, bool> predicate);`
- `private bool IsQuietCornerLanceMove(Move move);`
- `private int CentralPawnsAdvanced();`
- `private bool IsInitialCentralPawnPush(Move move);`
- `private bool CanCaptureImmediately(int target);`

### 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step02のstarter](../KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#タスク一覧を開いて始める)
- [Step03のstarter](../KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#タスク一覧を開いて始める)
- [Step04のstarter](../KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#タスク一覧を開いて始める)
- [Step05のstarter](../KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md#タスク一覧を開いて始める)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter/KifuwarabeShogiMaple.Step09_PracticeOptions.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 9 --target Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step09_PracticeOptions.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
