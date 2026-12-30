# Step04：SFENの駒配置を表示する

完成済みの部品にSFEN文字列を渡して、返された盤を使います。初回はパーサーの中身を実装しません。学ぶのは、メソッドへの入力と、戻り値を次の処理へ渡すことです。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step04プロジェクトの **Step04-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 4 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step04-`** と入力します。
4. 最初の **Step04-06** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. SfenBoard.Readへ盤面の文字列を渡し、返されたBoardを受け取る。
2. 受け取ったBoardを表示する。

数字の解釈・成駒の読み取り・不正文字の検査は完成済みです。旧Step04-01～05は初回の実装対象から外しました。最初の課題はStep04-06です。

使う土台：Step02の盤を利用する。Step03の初期配置生成への依存は不要。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step04-06** [SfenBoardExample.cs](starter/src/Development/Examples/SfenBoardExample.cs) — `Show`
  SFENを完成済みの部品で読み、返された盤を表示する。

  **今回作るもの**

  placementの配置を画面に表示します。完成済みの`SfenBoard.Read`へ文字列を渡すと、駒を配置した新しい`Board`が返ります。
  そのBoardを変数で受け取り、使い慣れた`BoardText.Print`へ渡してください。パーサーの中を読む必要はありません。

  **入力と結果の例**

  `"9/9/9/9/9/9/9/9/9"`を渡すと空の盤が返ります。`"4k4/9/9/9/9/9/9/9/4K4"`なら上段の中央にk、下段の中央にKがある盤です。
  手番・持ち駒・手数は含めません。不正な盤面文字列では`FormatException`になります。今回はその例外を捕まえず、呼び出し元へそのまま伝えます。

  **実装要件（必須）：**

  - SfenBoard.Read(placement)を呼び、返されたBoardを変数で受け取る。
  - 受け取ったBoardをBoardText.Printへ渡す。パース処理や盤への駒の配置は実装しない。

  **実装前に必ず読む：** [仕様参照](docs/Step04-06-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step04-01：`ReadEmptyCount` — 完成済みのSFENパーサー内部。自作はAdvanced/SfenParserの任意の発展課題。
- Step04-02：`ReadRank` — 完成済みのSFENパーサー内部。自作はAdvanced/SfenParserの任意の発展課題。
- Step04-03：`Read` — 完成済みのSFENパーサー内部。自作はAdvanced/SfenParserの任意の発展課題。
- Step04-04：`ReadUnpromotedPiece` — 完成済みのSFENパーサー内部。自作はAdvanced/SfenParserの任意の発展課題。
- Step04-05：`ReadPromotedPiece` — 完成済みのSFENパーサー内部。自作はAdvanced/SfenParserの任意の発展課題。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 4
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step04: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step04: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step04: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

空の盤・２つの玉・平手初期局面・成駒の配置を、入力例どおりに表示できるか自動判定します。パーサー内部の自作は要求しません。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step04-Specifications.md)
- [ヒント一覧](hints/Step04-Hints.md)
- [項目別ヒント](hints/tasks/Step04-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

SFENパーサーを自作したい場合だけ、Advanced/SfenParser/Parser-Guide.mdへ進みます。通常のレッスンを進めるために解く必要はありません。

</details>

## 内部も自作したくなったら（任意）

[発展課題を開く](D:/github.com/muzudho/KifuwarabeShogiMaple/Advanced/SfenParser/Parser-Guide.md)。初回の合格や次のStepへ進むために取り組む必要はありません。
