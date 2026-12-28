# Step05：自分で書くためのstarter

[実装する順番](implementation-order.md)：**Step05-01** から番号順に進めます。

[課題文](../exercises/README.md) ・ [ヒント](../hints/README.md) ・ [解答例](../solutions/README.md)

フォルダー、クラス、継承関係、メソッドの引数・戻り値をお手本とそろえた、実際に編集するためのプロジェクトです。`src/Program.cs` は起動と結果表示の準備として記入済みです。型・定数・フィールドの宣言も記入済みで、`TODO` と `NotImplementedException` の箇所を実装します。

ひな形のままでもビルドできますが、実行すると未実装箇所で止まります。例外を消すだけでは完成ではありません。課題の動作を実装し、動作確認コマンドで調べてください。

## 今回書くファイルとメソッド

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

## ビルド・実行・動作確認

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/KifuwarabeShogiMaple.Step05_LegalMove.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 5 --target Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step05_LegalMove.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

## 別の場所へ持ち出す

`Scripts/Export-Starter.py` を使うと、必要な前段階の部品も集めて、共通の `src/` と段階別の `studies/` を持つ作業用プロジェクトへデプロイできます。次の段階も同じソリューションフォルダーとプロジェクト名を指定します。既定は確認のみで、`--apply` を付けたときだけ反映します。自作コードは保持し、新しい部品と復習用リンクを追加します。

[課題文の事前準備](../exercises/README.md) ・ [書き出しの詳しい説明](../../../docs/StarterExport.md)
