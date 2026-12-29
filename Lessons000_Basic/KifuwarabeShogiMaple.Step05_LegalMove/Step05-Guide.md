# Step05：合法手を一覧にする

盤と駒を表せるようになったので、いよいよ「指してよい手」を作りましょう。思考エンジンが指し手を選ぶための、将棋のルールを組み立てます。

駒の動き、途中の障害物、成り、駒取り、駒打ちを扱い、自分の玉が王手のままになる手などを除きます。１手進めた局面を作ることも、このステップで学びます。

完成すると、指定した局面の合法手を一覧にできます。次は、その中から１手を選んで対局してみます。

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
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 5
```

表示を確認し、配置する場合は `--apply` を付けます。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 5 --apply
```

自作のsrcを保持し、新しい部品とこのStepの入口を追加します。配置後は、作業先のソリューションを開き、Step05プロジェクトの **Step05-Guide.md** から進めてください。

<details>
<summary>同じStepの教材を新版に更新するとき</summary>

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 5 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 5 --refresh --apply
```

未編集の教材を更新し、自作コードや追記したメモは保持します。自作コードを初期化してやり直す操作ではありません。

</details>

## タスク一覧を開いて始める

1. Visual Studioで、このStepの作業用プロジェクトを開きます。
2. **［表示］→［タスク一覧］** を開きます。ショートカットは **Ctrl+\ を押してから T** です。
3. **［説明］列を昇順**にして、検索欄へ **`Step05-`** と入力します。
4. 最初の **Step05-01** から始めます。`[01] 仕様参照`で読む資料・節を確認し、仕様を読んでから`[00] 実装`をダブルクリックします。

`[02]`以降のヒントは、困ったときだけ開きます。本文は別のC#ファイルの `#region ヒント本文` にあります。実装するのは `[00]` の箇所です。

**タスク一覧に出ないときは、ファイルを保存して、このStepのプロジェクトを一度ビルドしてください。** それでも出ない場合は、表示範囲・コメントの選択・検索欄の段階番号を確認します。

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。下の一覧にある課題の順に進めてください。

## 実装すること

1. 平手初期局面とSFEN全体を読み、指定された着手列を順に反映する。対局用の局面では両玉などの成立条件も検証する。
2. 駒の移動、進路をふさぐ駒、成り、取った駒の持ち駒化、駒打ちを扱う。
3. 自玉を王手にさらす手、二歩、行き所のない駒、打ち歩詰めなどの禁じ手を除く。
4. 指し手をUSI表記へ変換する。１行１手の確認用出力は準備済み。指し手の良し悪しや探索は扱わない。

使う土台：Step02〜04を土台にする。駒を動かす規則はこの段階で加える。

取り次ぎ・起動・確認用表示などの共通用具は準備済みです。

## 実装する順番

- [ ] **Step05-01** [Pieces.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Exists`
  空マスと駒を区別する。

  **実装前に必ず読む：** [仕様参照](docs/Step05-01-Spec.cs)

- [ ] **Step05-02** [Pieces.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `Square`
  配列の位置をUSIのマス表記に変換する。

  **実装前に必ず読む：** [仕様参照](docs/Step05-02-Spec.cs)

- [ ] **Step05-03** [Pieces.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs) — `ToUsi`
  指し手をUSIの文字列にする。

  **実装前に必ず読む：** [仕様参照](docs/Step05-03-Spec.cs)

- [ ] **Step05-04** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Side`
  先手・後手を持ち駒配列の添字に変換する。

  **実装前に必ず読む：** [仕様参照](docs/Step05-04-Spec.cs)

- [ ] **Step05-05** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `ReadPiece`
  駒の文字を駒の種類に変換する。

  **実装前に必ず読む：** [仕様参照](docs/Step05-05-Spec.cs)

- [ ] **Step05-06** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Promoted`
  成る前の種類から成駒の種類を求める。

  **実装前に必ず読む：** [仕様参照](docs/Step05-06-Spec.cs)

- [ ] **Step05-07** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Unpromoted`
  成駒を元の種類に戻す。

  **実装前に必ず読む：** [仕様参照](docs/Step05-07-Spec.cs)

- [ ] **Step05-08** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `FarRank`
  手番側から見た、相手陣側からの段数を求める。

  **実装前に必ず読む：** [仕様参照](docs/Step05-08-Spec.cs)

- [ ] **Step05-09** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `DeadRank`
  そこに置くと動けなくなる駒かを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step05-09-Spec.cs)

- [ ] **Step05-12** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadBoard`
  文字で表した盤をPieceの配列へ変換する。

  **実装前に必ず読む：** [仕様参照](docs/Step05-12-Spec.cs)

- [ ] **Step05-13** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `Start`
  平手初期局面を作る。

  **実装前に必ず読む：** [仕様参照](docs/Step05-13-Spec.cs)

- [ ] **Step05-14** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadSfen`
  盤・手番・持ち駒を読んで局面を作る。

  **実装前に必ず読む：** [仕様参照](docs/Step05-14-Spec.cs)

- [ ] **Step05-15** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `ReadCommandStart`
  startposとsfenを読み分け、続きの入力位置も返す。

  **実装前に必ず読む：** [仕様参照](docs/Step05-15-Spec.cs)

- [ ] **Step05-17** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PathClear`
  飛び道具の途中に駒がないかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step05-17-Spec.cs)

- [ ] **Step05-18** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `CanReach`
  駒の動きとPathClearを使い、移動先に届くかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step05-18-Spec.cs)

- [ ] **Step05-19** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `PawnInFile`
  同じ筋に自分の歩があるかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step05-19-Spec.cs)

- [ ] **Step05-20** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `Apply`
  １手進めた新しい局面を作る。

  **実装前に必ず読む：** [仕様参照](docs/Step05-20-Spec.cs)

- [ ] **Step05-21** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `InCheck`
  玉が相手の駒に狙われているかを調べる。

  **実装前に必ず読む：** [仕様参照](docs/Step05-21-Spec.cs)

- [ ] **Step05-22** [Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) — `LegalMoves`
  準備した判定をまとめ、合法手を列挙する。打ち歩詰めの確認では自分自身も呼ぶ。

  **実装前に必ず読む：** [仕様参照](docs/Step05-22-Spec.cs)

- [ ] **Step05-26** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FindLegalMove`
  USI文字列に合う合法手を探す。

  **実装前に必ず読む：** [仕様参照](docs/Step05-26-Spec.cs)

- [ ] **Step05-27** [Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs) — `FromCommand`
  入力された初期局面と指し手列から、現在の局面を作る。

  **実装前に必ず読む：** [仕様参照](docs/Step05-27-Spec.cs)

１つ書いたら保存してビルドします。途中では、未実装のメソッドを呼ぶとNotImplementedExceptionで止まることがあります。一覧が終わったら、次の自動判定へ進みます。

<details>
<summary>準備済みの部品（実装不要）</summary>

- Step05-10：`Position` — 局面のデータをフィールドへ保存する初期化。
- Step05-11：`BlackToMove` — 保持した手番を公開するアクセサー。
- Step05-16：`CheckSearchTime` — 各処理が共有する時計の監視用具。
- Step05-23：`AllLegalMoves` — 合法手を公開するだけの取り次ぎ。
- Step05-24：`After` — 局面を進める処理を公開するだけの取り次ぎ。
- Step05-25：`ResearchInCheck` — 王手の判定を公開するだけの取り次ぎ。

</details>

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、次の２行を実行します。
3. デプロイと同じ設定ファイルから対象Stepを探し、ビルドと判定を自動で行います。プロジェクトやDLLのパスを手で合わせる必要はありません。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 5
```

設定ファイル名を変えている場合は、`--config`にそのファイルを指定します。設定内の相対パスは、設定ファイルがある場所を基準にします。ビルド構成はReleaseです。Debugを使う場合は`--configuration Debug`を追加します。

DLLの場所は、ビルド後にMSBuildから取得します。対象フレームワーク名や出力先を変えても、ここにDLLのパスを書き直す必要はありません。ビルドに失敗した場合は判定を中止し、古いDLLを判定しません。

自動判定は、必要な入力を自分のプログラムへ送り、出力を確認して終了します。**判定の前にdotnet runで手動起動する必要はありません。**

| 表示 | 判定と次にすること |
| --- | --- |
| `PASS Step05: 用意した確認例をすべて通過しました。` | この自動チェックは合格です。問題文の実装要件も確認できたら、次の課題へ進めます。 |
| `FAIL Step05: ...` | この自動チェックは不合格です。続く説明や実際の出力を読み、実装を直して、保存・ビルド・判定をやり直します。 |
| `判定中止 Step05: ...` またはビルドエラー | 動作の判定はしていません。設定やビルドエラーを直し、同じコマンドを実行します。 |
| プロジェクトが見つからない | 設定ファイルの作業先・プロジェクト名と、指定した段階をデプロイ済みかを確認します。 |
| 対象のDLLが見つからない | 段階番号、ビルド成功、プロジェクトの出力設定を確認します。 |

PASSは用意した動作例を通過した意味です。すべての局面の正しさや、指定したメソッドを使ったかなど、実装の書き方を保証する判定ではありません。問題文の「実装要件（必須）」も自分のコードと照合してください。

USIの段階を手動で起動した場合、画面が止まって見えてもコマンド入力を待っていることがあります。手動確認を終えるときはquitを入力します。自動判定では、この操作も判定ツールが行います。

<details>
<summary>手動で確かめる動作例・お手本の実行（任意）</summary>

- 平手開始局面の合法手が重複なく30手で、7g7f と 2g2f を含むこと。
- 引数に "startpos moves 7g7f 3c3d" を渡し、移動後の局面の手を出すこと。
- 王手中の局面、成りや駒打ちの局面を自分でも用意し、禁じ手が混じらないか確認する。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

</details>

## 必要なときに開く資料

- [このStepの仕様参照先一覧](docs/Step05-Specifications.md)
- [ヒント一覧](hints/Step05-Hints.md)
- [項目別ヒント](hints/tasks/Step05-HintIndex.md)

仕様には共通の規約が、メソッドのドキュメントコメントには引数・戻り値・副作用が書かれています。実装要件は必須、ヒントは任意です。

<details>
<summary>スケルトンを直接利用するときの補足</summary>

### ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Foundation/Step05_LegalPosition/Pieces.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs)

- `bool Exists (getter)`
- `private static string Square(int index);`
- `public string ToUsi();`

### [Engine/Foundation/Step05_LegalPosition/Position.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.cs)

- `private Position(Piece[] board, int[, ] hands, bool black);`
- `public static Position Start();`
- `public static Position FromCommand(string[] words);`
- `private static (Position State, int Cursor) ReadCommandStart(string[] words);`
- `private Move FindLegalMove(string usi);`
- `private static Piece[] ReadBoard(Board source);`
- `private static Position ReadSfen(string placement, string turn, string inventory);`
- `bool BlackToMove (getter)`
- `public IEnumerable<Move> AllLegalMoves();`
- `public Position After(Move move);`
- `bool ResearchInCheck (getter)`

### [Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs)

- `private IEnumerable<Move> LegalMoves(bool allowDrops = true);`
- `private bool PawnInFile(int file);`
- `private Position Apply(Move move);`
- `private bool InCheck(bool side);`
- `private bool CanReach(Piece piece, int from, int to);`
- `private bool PathClear(int from, int to, int dx, int dy);`
- `private int FarRank(int square);`
- `private static int Side(bool black);`
- `private static bool DeadRank(PieceKind kind, int distance);`
- `private static PieceKind ReadPiece(char symbol);`
- `private static PieceKind Promoted(PieceKind kind);`
- `private static PieceKind Unpromoted(PieceKind kind);`

### [Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs](starter/src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs)

- `private static void CheckSearchTime();`

### 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step02のstarter](../KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#タスク一覧を開いて始める)
- [Step03のstarter](../KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#タスク一覧を開いて始める)
- [Step04のstarter](../KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#タスク一覧を開いて始める)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

### 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/KifuwarabeShogiMaple.Step05_LegalMove.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 5 --target Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step05_LegalMove.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

</details>
