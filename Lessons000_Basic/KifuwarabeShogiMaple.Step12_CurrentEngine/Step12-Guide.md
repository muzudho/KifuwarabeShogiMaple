# Step12：実戦用USIエンジンとして動かす

育ててきた思考処理を、GUIから使える形にまとめましょう。Step01で始めたUSIのやり取りを、局面・設定・持ち時間付きの思考へ広げます。

このステップでは、GUIからオプションや局面を受け取り、探索を始め、結果を送る流れをつなぎます。停止や新しい対局の命令も扱い、思考中の状態と応答のタイミングを整理します。

完成すると、GUIから設定を変えながら対局できる思考エンジンになります。起動や開発用コマンドの振り分けは準備済みなので、USIで対局を進める処理に取り組みます。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 12
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 12 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step12プロジェクトの **Step12-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 12 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 12 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step12-`** と入力します。
4. 最初の **Step12-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. USIの接続確認、オプションの公開と設定、局面設定、時間条件つきの探索、停止、新しい対局、終了を扱う。
2. 待機や探索の状態を区別し、通信の応答と探索結果の出力が混線しないようにする。診断用の出力をプロトコルの返事へ混ぜない。
3. 起動入口と研究用コマンドへの振り分けは準備済み。その入口からUSIの対局処理が動くことを確認する。
4. 実戦用のオプションはこの段階に置く。最初の投了エンジンへ後の設定を持ち込まない。

使う土台：先行段階の必要な部品を統合する。仕様の詳細は docs/GrowthStageDesign.md と公開するUSIオプションを参照。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step12-01** [UsiProtocol.cs](starter/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs) — `Run`
  これまでの機能を、USIの入力・オプション・探索開始につなぐ。

  **実装前に必ず読む：** [仕様参照](docs/Step12-01-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step12-02：`Run` — 開発用コマンドと通常起動を振り分ける入口。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 12
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step12: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step12: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step12: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- USI対応GUIと接続し、開始・指し手のやり取り・終了・次の対局を試す。
- Scripts/Test-Usi.py をこの段階のビルドに対して実行し、停止や持ち時間も確認する。
- Reference とStep12は同じ起動処理を共有する。お手本の実体を複製しない。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step12-Specifications.md)
- [ヒント一覧](hints/Step12-Hints.md)
- [項目別ヒント](hints/tasks/Step12-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [ReferenceApplication.cs](starter/src/ReferenceApplication.cs)

- `public static void Run(string[] args);`

### [Protocol/Step12_CurrentEngine/UsiProtocol.cs](starter/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs)

- `public static void Run();`

### 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step01のstarter](../KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md#タスク一覧を開いて始める)
- [Step02のstarter](../KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#タスク一覧を開いて始める)
- [Step03のstarter](../KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#タスク一覧を開いて始める)
- [Step04のstarter](../KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#タスク一覧を開いて始める)
- [Step05のstarter](../KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md#タスク一覧を開いて始める)
- [Step06のstarter](../KifuwarabeShogiMaple.Step06_RandomMove/Step06-Guide.md#タスク一覧を開いて始める)
- [Step07のstarter](../KifuwarabeShogiMaple.Step07_MaterialGain/Step07-Guide.md#タスク一覧を開いて始める)
- [Step08のstarter](../KifuwarabeShogiMaple.Step08_RepetitionHistory/Step08-Guide.md#タスク一覧を開いて始める)
- [Step09のstarter](../KifuwarabeShogiMaple.Step09_PracticeOptions/Step09-Guide.md#タスク一覧を開いて始める)
- [Step10のstarter](../KifuwarabeShogiMaple.Step10_LearnedEvaluation/Step10-Guide.md#タスク一覧を開いて始める)
- [Step11のstarter](../KifuwarabeShogiMaple.Step11_Search/Step11-Guide.md#タスク一覧を開いて始める)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter/KifuwarabeShogiMaple.Step12_CurrentEngine.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 12 --target Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step12_CurrentEngine.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
