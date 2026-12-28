# Step05：自分で書くためのstarter

<!-- lesson-introduction -->
盤と駒を表せるようになったので、いよいよ「指してよい手」を作りましょう。思考エンジンが指し手を選ぶための、将棋のルールを組み立てます。

駒の動き、途中の障害物、成り、駒取り、駒打ちを扱い、自分の玉が王手のままになる手などを除きます。１手進めた局面を作ることも、このステップで学びます。

完成すると、指定した局面の合法手を一覧にできます。次は、その中から１手を選んで対局してみます。
<!-- /lesson-introduction -->

[実装し終わったら：ビルドして合否を確認する](#実装後の判定)

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。実装手順に表示されている課題の順に進めてください。

実装するのは「実装する順番」のチェック項目だけです。取り次ぎ・起動・表示などの共通用具は準備済みにしました。準備済みの番号はタスク一覧に出ません。

[実装する順番](implementation-order.md)：**Step05-01** から番号順に進めます。

[課題文](../exercises/README.md) ・ [ヒント](../hints/README.md) ・ [解答例](../solutions/README.md)

フォルダー、クラス、継承関係、メソッドの引数・戻り値をお手本とそろえた、実際に編集するためのプロジェクトです。`src/Program.cs` は起動と結果表示の準備として記入済みです。型・定数・フィールドの宣言も記入済みで、`TODO` と `NotImplementedException` の箇所を実装します。

ひな形のままでもビルドできますが、実行すると未実装箇所で止まります。例外を消すだけでは完成ではありません。課題の動作を実装し、動作確認コマンドで調べてください。

## 実装後の判定

1. Visual Studioで編集したファイルをすべて保存します。
2. PowerShellまたはVisual Studioのターミナルで、配布元リポジトリーのルートへ移動します。
3. ビルドに成功してから、判定コマンドを実行します。

```powershell
Set-Location -LiteralPath 'D:/github.com/muzudho/KifuwarabeShogiMaple'
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/KifuwarabeShogiMaple.Step05_LegalMove.Starter.csproj -c Release
```

```powershell
python Scripts/Check-Exercise.py --step 5 --target Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step05_LegalMove.Starter.dll
```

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


## タスク一覧から実装箇所へ移動する

1. Visual Studioの **［表示］→［タスク一覧］** を開きます。標準のショートカットは **Ctrl+\ を押してから T** です。
2. 表示対象を選ぶ欄があれば **［コメント］** を選び、**［説明］列を昇順**に並べます。
3. タスク一覧の検索欄に **`Step05-`** と入力して、この段階のTODOに絞ります。
4. 項目番号は変えず、`[00]` が実装、`[01]` が必読資料への案内、`[02]` 以降が任意のヒントです。項目を選んだら、コードを書く前に必ず `[01]` の仕様をダブルクリックして読んでください。

本体は **■ 実装：**、出典一覧は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

仕様参照は、共通資料のファイル名と読む節を示す出典一覧です。ソリューションエクスプローラーの docs/References から指定された資料を開いて読んでください。[この段階の仕様一覧](../docs/README.md)からも開けます。

ヒント行には困り事の見出しだけを表示し、本文は実装ファイルとは別の、コメントだけのC#ファイルに置いています。タスク一覧のヒントをダブルクリックすると、そのヒント専用ファイルへ移動します。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときに展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](../hints/tasks/README.md)からも開けます。

「現在のプロジェクト」だけでは、リンクされた前段階のTODOも含まれるため、段階番号で絞ります。検索欄が見当たらない場合も、説明列を番号順に並べて `Step05-` のまとまりから進められます。

番号は `01`～`99`、`HH100`～`HH999`、`HHH1000`～`HHH9999` と続けます。３桁以上では数字の桁数より１個少ないHを付け、Hと数字の間は区切りません。既存の番号を振り直さず、文字コード順でもこの順番になります。これは本教材での約束です。VS2026の説明列が使う比較方式は実画面では未確認です。

TODOコメントを残しておけば、行が増えても移動できます。完了した項目を一覧から外したい場合は、同じ項目番号の本体・仕様・ヒントのコメントの先頭の `TODO` を `完了` などへ変更します。

**タスク一覧に表示されないときは、ソースを保存し、取り組んでいるレッスンのプロジェクトを一度ビルドしてください。** ビルド後に少し待ってから、タスク一覧を確認します。それでも見つからない場合は、検索欄の段階番号や表示範囲、［コメント］の選択を確認してください。

[タスク一覧の公式説明](https://learn.microsoft.com/en-us/visualstudio/ide/using-the-task-list)（検索欄とその表示位置は、このPCのVS2026では未確認です）。拡張機能や移動スクリプトは不要です。

## ファイルとメソッドの配置（準備済みを含みます）

### [Engine/Foundation/Step05_LegalPosition/Pieces.cs](src/Engine/Foundation/Step05_LegalPosition/Pieces.cs)

- `bool Exists (getter)`
- `private static string Square(int index);`
- `public string ToUsi();`

### [Engine/Foundation/Step05_LegalPosition/Position.cs](src/Engine/Foundation/Step05_LegalPosition/Position.cs)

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

### [Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs](src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs)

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

### [Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs](src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs)

- `private static void CheckSearchTime();`

## 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step02のstarter](../../KifuwarabeShogiMaple.Step02_EmptyBoard/starter/README.md)
- [Step03のstarter](../../KifuwarabeShogiMaple.Step03_InitialPosition/starter/README.md)
- [Step04のstarter](../../KifuwarabeShogiMaple.Step04_SfenBoard/starter/README.md)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

## 手動で起動する場合（任意）

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/KifuwarabeShogiMaple.Step05_LegalMove.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 5 --target Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step05_LegalMove.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

## 別の場所へ持ち出す

`Scripts/Deploy-Starter.py` を使うと、必要な前段階の部品も集めて、共通の `src/` と段階別の `studies/` を持つ作業用プロジェクトへデプロイできます。次の段階も同じソリューションフォルダーとプロジェクト名を指定します。既定は確認のみで、`--apply` を付けたときだけ反映します。自作コードは保持し、新しい部品と復習用リンクを追加します。

[課題文の事前準備](../exercises/README.md) ・ [書き出しの詳しい説明](../../../docs/StarterExport.md)
