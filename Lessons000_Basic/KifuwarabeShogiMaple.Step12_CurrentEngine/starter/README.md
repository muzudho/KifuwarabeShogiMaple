# Step12：自分で書くためのstarter

[実装する順番](implementation-order.md)：**Step12-01** から番号順に進めます。

[課題文](../exercises/README.md) ・ [ヒント](../hints/README.md) ・ [解答例](../solutions/README.md)

フォルダー、クラス、継承関係、メソッドの引数・戻り値をお手本とそろえた、実際に編集するためのプロジェクトです。`src/Program.cs` は起動と結果表示の準備として記入済みです。型・定数・フィールドの宣言も記入済みで、`TODO` と `NotImplementedException` の箇所を実装します。

ひな形のままでもビルドできますが、実行すると未実装箇所で止まります。例外を消すだけでは完成ではありません。課題の動作を実装し、動作確認コマンドで調べてください。

## 今回書くファイルとメソッド

### [ReferenceApplication.cs](src/ReferenceApplication.cs)

- `public static void Run(string[] args);`

### [Protocol/Step12_CurrentEngine/UsiProtocol.cs](src/Protocol/Step12_CurrentEngine/UsiProtocol.cs)

- `public static void Run();`

## 記入済みの補助コード

確認用・研究用の処理はこの課題の空欄にしていません。必要なときに利用できる記入済みコードとして置いてあります。

- [Development/DevelopmentCommands.cs](src/Development/DevelopmentCommands.cs)
- [Development/Regression/BeginnerPawnExchangeRegression.cs](src/Development/Regression/BeginnerPawnExchangeRegression.cs)
- [Development/Regression/BishopExchangeRegression.cs](src/Development/Regression/BishopExchangeRegression.cs)
- [Development/Regression/ForcedMateInThreeRegression.cs](src/Development/Regression/ForcedMateInThreeRegression.cs)
- [Development/Regression/FourReplyMateRegression.cs](src/Development/Regression/FourReplyMateRegression.cs)
- [Development/Regression/LegalityRegression.cs](src/Development/Regression/LegalityRegression.cs)
- [Development/Regression/NonPerpetualRepetitionRegression.cs](src/Development/Regression/NonPerpetualRepetitionRegression.cs)
- [Development/Regression/QuietFourfoldRegression.cs](src/Development/Regression/QuietFourfoldRegression.cs)
- [Development/Regression/ThinkBudgetRegression.cs](src/Development/Regression/ThinkBudgetRegression.cs)
- [Development/Research/AvoidPolicyResearch.cs](src/Development/Research/AvoidPolicyResearch.cs)
- [Development/Research/BudgetResearch.cs](src/Development/Research/BudgetResearch.cs)
- [Development/Research/PerpetualResearch.cs](src/Development/Research/PerpetualResearch.cs)

## 前の段階で書いたコードを引き継ぐ

このstarterは、次の段階のstarterのファイルへ直接リンクしています。完了した実装がそのまま使われ、完成済みのお手本へ置き換わることはありません。

- [Step01のstarter](../../KifuwarabeShogiMaple.Step01_Resign/starter/README.md)
- [Step02のstarter](../../KifuwarabeShogiMaple.Step02_EmptyBoard/starter/README.md)
- [Step03のstarter](../../KifuwarabeShogiMaple.Step03_InitialPosition/starter/README.md)
- [Step04のstarter](../../KifuwarabeShogiMaple.Step04_SfenBoard/starter/README.md)
- [Step05のstarter](../../KifuwarabeShogiMaple.Step05_LegalMove/starter/README.md)
- [Step06のstarter](../../KifuwarabeShogiMaple.Step06_RandomMove/starter/README.md)
- [Step07のstarter](../../KifuwarabeShogiMaple.Step07_MaterialGain/starter/README.md)
- [Step08のstarter](../../KifuwarabeShogiMaple.Step08_RepetitionHistory/starter/README.md)
- [Step09のstarter](../../KifuwarabeShogiMaple.Step09_PracticeOptions/starter/README.md)
- [Step10のstarter](../../KifuwarabeShogiMaple.Step10_LearnedEvaluation/starter/README.md)
- [Step11のstarter](../../KifuwarabeShogiMaple.Step11_Search/starter/README.md)

リンク先を編集すると前の段階の自分のコードも変わります。変更したときは、前の段階の動作確認も行ってください。番号が前のすべての段階へ依存するわけではなく、この一覧の土台だけが必要です。

別の場所ですでに書いている場合は、お手本と対応する同名のクラス・メソッドの中身を移して使えます。自動で既存の解答を上書きする処理はありません。Referenceやsolutionsへのリンク先は編集せず、このstarterを編集してください。

## ビルド・実行・動作確認

リポジトリーのルートで実行します。

```powershell
dotnet build Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter/KifuwarabeShogiMaple.Step12_CurrentEngine.Starter.csproj -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter -c Release --no-build
python Scripts/Check-Exercise.py --step 12 --target Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/starter/bin/Release/net8.0/KifuwarabeShogiMaple.Step12_CurrentEngine.Starter.dll
```

確認対象はこのstarterのDLLです。解答例のDLLを指定すると、自分が書いた内容の確認になりません。PASSは用意した例を通った意味で、すべての条件を保証するものではありません。

## 別の場所へ持ち出す

`Scripts/Export-Starter.py` を使うと、必要な前段階の部品も集めて、共通の `src/` と段階別の `studies/` を持つ作業用プロジェクトへデプロイできます。次の段階も同じソリューションフォルダーとプロジェクト名を指定します。既定は確認のみで、`--apply` を付けたときだけ反映します。自作コードは保持し、新しい部品と復習用リンクを追加します。

[課題文の事前準備](../exercises/README.md) ・ [書き出しの詳しい説明](../../../docs/StarterExport.md)
