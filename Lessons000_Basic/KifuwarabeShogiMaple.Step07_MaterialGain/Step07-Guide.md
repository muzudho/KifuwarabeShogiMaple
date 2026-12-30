# Step07：駒得で候補を絞る

ランダムに指すだけの状態から、駒の損得を考える思考エンジンへ進みましょう。１手指した後、自分と相手の駒を点数で比べます。

このステップでは、盤上の駒と持ち駒を評価し、最も点数のよい候補を残します。手を進めると相手の手番になるので、「誰から見た点数か」を意識することが大切です。

完成すると、駒得を優先して１手を選べます。同点の候補から選ぶ部分や通信への取り次ぎは、用意済みの処理を利用します。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 7
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 7 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step07プロジェクトの **Step07-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 7 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 7 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step07-`** と入力します。
4. 最初の **Step07-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 駒に点数を与え、指した後の自分と相手の駒の差を比較する。持ち駒や成りも取り決めに沿って扱う。
2. 最高点の候補をすべて残し、同点候補の選択は既存のランダム選択へ任せる。
3. 合法手がないときの投了とUSI通信は再利用する。候補の絞り込みだけを上書きする。

使う土台：Step06へ方策を上乗せする。何手も先を読む探索はまだ不要。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step07-01** [Position.Material.cs](starter/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs) — `Material`
  指定した側から見た駒の損得を点数にする。

  **実装前に必ず読む：** [仕様参照](docs/Step07-01-Spec.cs)

- [ ] **Step07-03** [Position.Material.cs](starter/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs) — `ResearchOrderScore`
  捕獲する駒と成りの情報から、候補の並べ替え用の点数を求める。

  **実装前に必ず読む：** [仕様参照](docs/Step07-03-Spec.cs)

- [ ] **Step07-05** [MaterialGainPolicy.cs](starter/src/Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs) — `Candidates`
  合法手を駒得で比べ、有望な候補を返す。

  **実装前に必ず読む：** [仕様参照](docs/Step07-05-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step07-02：`ResearchEvaluation` — 評価関数の結果を公開するだけの取り次ぎ。
- Step07-04：`MaterialGainPolicy` — 継承元への初期化の接続。
- Step07-06：`ChooseMove` — 通信から駒得方策への取り次ぎ。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 7
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step07: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step07: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step07: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- position sfen 4k4/9/9/4r4/4R4/9/9/9/4K4 b - 1 の後に go を送り、bestmove 5e5d になること。
- 同点候補のある局面と合法手のない局面でも試す。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step07_MaterialGain -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step07-Specifications.md)
- [ヒント一覧](hints/Step07-Hints.md)
- [項目別ヒント](hints/tasks/Step07-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs](starter/src/Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs)

- `public MaterialGainPolicy(Position position) : base(position);`
- `protected override IEnumerable<Move> Candidates();`

### [Engine/Policy/Step07_MaterialGain/Position.Material.cs](starter/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs)

- `int ResearchEvaluation (getter)`
- `internal int ResearchOrderScore(Move move);`
- `private int Material(bool own);`

### [Protocol/Step07_MaterialGain/MaterialGainUsiProgram.cs](starter/src/Protocol/Step07_MaterialGain/MaterialGainUsiProgram.cs)

- `protected override string ChooseMove();`

### 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step01のstarter](../KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md#タスク一覧を開いて始める)
- [Step02のstarter](../KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#タスク一覧を開いて始める)
- [Step03のstarter](../KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#タスク一覧を開いて始める)
- [Step04のstarter](../KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#タスク一覧を開いて始める)
- [Step05のstarter](../KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md#タスク一覧を開いて始める)
- [Step06のstarter](../KifuwarabeShogiMaple.Step06_RandomMove/Step06-Guide.md#タスク一覧を開いて始める)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step07_MaterialGain/starter/KifuwarabeShogiMaple.Step07_MaterialGain.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step07_MaterialGain/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 7 --target Lessons000_Basic/KifuwarabeShogiMaple.Step07_MaterialGain/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step07_MaterialGain.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
