# Step01：USIで接続して投了する

まずは、将棋GUIとやり取りできる、小さな思考エンジンを作りましょう。GUIから命令を受け取り、必要な返事をして、投了を伝えます。

このステップで学ぶのは、「次の１手を決める処理」と「決まった結果をGUIへ伝える処理」のつなぎ方です。USIという通信の決まりを調べながら、命令に応答する部分を書いていきます。

完成すると、GUIとの接続確認から、投了して終了するまでの流れが動きます。ここから、盤や指し手を少しずつ育てていきます。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step01プロジェクトの **Step01-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step01-`** と入力します。
4. 最初の **Step01-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 投了を選ぶ方策を実装し、USIで定められた応答値を返す。値の表記は共通資料で調べる。
2. 起動確認と準備確認のコマンドに、USI資料U3で定める応答を返す。エンジン名はNameの値、作者名はmuzudhoとする。
3. 通常の思考開始には投了を１回通知する。詰将棋の解答要求には未対応を通知する。通信上の表記はUSI資料U2・U3で調べる。
4. 終了コマンドを判別して終了を知らせる。標準入力の読み取りと入力終端の処理は準備済み。盤面・探索・後の段階のオプションは持ち込まない。

5. この段階で扱わないコマンドは応答もエラー表示もせずに無視し、次のコマンドを待つ。未知・未対応であることを理由に例外を投げたり、思考エンジンを終了したりしない。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step01-01** [ResignPolicy.cs](starter/src/Engine/Policy/Step01_Resign/ResignPolicy.cs) — `ChooseMove`
  投了を表す文字列を返す。最初はこの１メソッドから。

  **実装前に必ず読む：** [仕様参照](docs/Step01-01-Spec.cs)

- [ ] **Step01-03** [ResignUsiProgram.cs](starter/src/Protocol/Step01_Resign/ResignUsiProgram.cs) — `HandleCommand`
  usi・isready・go・quitへの返事と、続行するかどうかを決める。

  **実装要件（必須）：**

  - 通常の go では、準備済みの ChooseMove() を呼び、指し手または投了の応答値を受け取ってください。
  - 受け取った値に bestmove コマンド名を付け、USI仕様の書式で１行だけ標準出力へ送ってください。
  - この通信処理内で投了の応答値を決め打ちせず、Step01-01 の方策による判断を利用してください。
  - go mate は通常の指し手要求と区別し、USI仕様の詰将棋解答が未対応である応答を送ってください。

  **実装前に必ず読む：** [仕様参照](docs/Step01-03-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step01-02：`ChooseMove` — 方策を差し替えるための取り次ぎ。
- Step01-04：`Run` — 標準入力を受け渡す共通の入力ループ。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 1
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step01: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step01: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step01: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- usi、isready、position startpos、go、quit をそれぞれ別の行で送る。対応する応答がUSI資料の定義どおりに現れ、終了すること。
- 空行をはさんだ入力、go mate、入力の終端でも試す。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step01-Specifications.md)
- [ヒント一覧](hints/Step01-Hints.md)
- [項目別ヒント](hints/tasks/Step01-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Policy/Step01_Resign/ResignPolicy.cs](starter/src/Engine/Policy/Step01_Resign/ResignPolicy.cs)

- `public virtual string ChooseMove();`

### [Protocol/Step01_Resign/ResignUsiProgram.cs](starter/src/Protocol/Step01_Resign/ResignUsiProgram.cs)

- `protected virtual string ChooseMove();`
- `public void Run();`
- `protected virtual bool HandleCommand(string[] words);`

### 前の段階で書いたコードを引き継ぐ

この段階には、先に完成させる必要のあるstarterはありません。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign/starter/KifuwarabeShogiMaple.Step01_Resign.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 1 --target Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step01_Resign.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
