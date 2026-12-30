# Step02：空の盤を表示する

通信の入口に続いて、今度は思考エンジンが扱う将棋盤を用意しましょう。９×９の81マスを、プログラムの中に保存できる形にします。

このステップで学ぶのは、将棋の「筋・段」と、配列の「何番目」を結び付けることです。盤のマスを空にし、指定した場所を読み書きするための位置を求めます。表示する道具は用意してあります。

完成すると、空の将棋盤を文字で表示できます。この盤が、次のステップで駒を並べる場所になります。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 2
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 2 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step02プロジェクトの **Step02-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 2 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 2 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step02-`** と入力します。
4. 最初の **Step02-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 81マスを区別して保持し、初期状態をすべて空にする。
2. 筋・段から格納位置を求め、盤外の座標を拒否する。表示とマスのアクセサーは準備済み。
3. 準備済みの表示処理を使って盤を確認する。駒の動きや手番はまだ不要。

使う土台：空の盤を表現する土台だけを作る。Step01の通信処理への依存は不要。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step02-01** [Board.cs](starter/src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Board`
  盤の81マスを、すべて駒なしにする。

  **実装前に必ず読む：** [仕様参照](docs/Step02-01-Spec.cs)

- [ ] **Step02-02** [Board.cs](starter/src/Engine/Foundation/Step02_EmptyBoard/Board.cs) — `Index`
  筋と段を配列の位置に変換する。

  **実装前に必ず読む：** [仕様参照](docs/Step02-02-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step02-03：`this[...].get` — 盤の格納先を読むためのアクセサー。
- Step02-04：`this[...].set` — 盤の格納先へ書くためのアクセサー。
- Step02-05：`Print` — 完成した盤を確認するための表示用具。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 2
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。確認中は、ビルド・実行ファイルの場所の確認・各動作確認の進捗と経過秒を表示します。時間がかかる処理では約１秒ごとに表示し、最後に全体の経過秒を表示します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step02: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step02: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step02: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- 起動すると９行×９マスがすべて . になること。表示の見出しをマス数に数えない。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step02_EmptyBoard -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step02-Specifications.md)
- [ヒント一覧](hints/Step02-Hints.md)
- [項目別ヒント](hints/tasks/Step02-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Foundation/Step02_EmptyBoard/Board.cs](starter/src/Engine/Foundation/Step02_EmptyBoard/Board.cs)

- `public Board();`
- `this[...] / get`
- `this[...] / set`
- `private static int Index(int file, int rank);`

### [Development/Examples/BoardText.cs](starter/src/Development/Examples/BoardText.cs)

- `public static void Print(Board board);`

### 前の段階で書いたコードを引き継ぐ

この段階には、先に完成させる必要のあるstarterはありません。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step02_EmptyBoard/starter/KifuwarabeShogiMaple.Step02_EmptyBoard.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step02_EmptyBoard/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 2 --target Lessons000_Basic/KifuwarabeShogiMaple.Step02_EmptyBoard/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step02_EmptyBoard.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
