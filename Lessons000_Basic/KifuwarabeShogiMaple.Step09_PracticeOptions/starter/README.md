# Step09：自分で書くためのstarter

[実装する順番](implementation-order.md)：**Step09-01** から番号順に進めます。

[課題文](../exercises/README.md) ・ [ヒント](../hints/README.md) ・ [解答例](../solutions/README.md)

フォルダー、クラス、継承関係、メソッドの引数・戻り値をお手本とそろえた、実際に編集するためのプロジェクトです。`src/Program.cs` は起動と結果表示の準備として記入済みです。型・定数・フィールドの宣言も記入済みで、`TODO` と `NotImplementedException` の箇所を実装します。

ひな形のままでもビルドできますが、実行すると未実装箇所で止まります。例外を消すだけでは完成ではありません。課題の動作を実装し、動作確認コマンドで調べてください。

## 今回書くファイルとメソッド

### [Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs](src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs)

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

## 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step02のstarter](../../KifuwarabeShogiMaple.Step02_EmptyBoard/starter/README.md)
- [Step03のstarter](../../KifuwarabeShogiMaple.Step03_InitialPosition/starter/README.md)
- [Step04のstarter](../../KifuwarabeShogiMaple.Step04_SfenBoard/starter/README.md)
- [Step05のstarter](../../KifuwarabeShogiMaple.Step05_LegalMove/starter/README.md)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

## ビルド・実行・動作確認

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter/KifuwarabeShogiMaple.Step09_PracticeOptions.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 9 --target Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step09_PracticeOptions.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

## 別の場所へ持ち出す

`Scripts/Export-Starter.py` を使うと、必要な前段階の部品も集めて、共通の `src/` と段階別の `studies/` を持つ作業用プロジェクトへデプロイできます。次の段階も同じソリューションフォルダーとプロジェクト名を指定します。既定は確認のみで、`--apply` を付けたときだけ反映します。自作コードは保持し、新しい部品と復習用リンクを追加します。

[課題文の事前準備](../exercises/README.md) ・ [書き出しの詳しい説明](../../../docs/StarterExport.md)
