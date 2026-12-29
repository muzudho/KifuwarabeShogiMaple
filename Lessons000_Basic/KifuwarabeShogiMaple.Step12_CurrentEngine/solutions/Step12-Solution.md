# Step12の解答例：実戦用USIエンジンとして動かす

[課題文へ戻る](../Step12-Guide.md#実装すること) ・ [ヒント一覧](../hints/Step12-Hints.md)

以下は動作する解答例です。唯一の書き方ではありません。作る動作を満たすか、自分の実装と比べてください。

共有ソースの実体は `KifuwarabeShogiMaple.Reference/src` の１箇所です。Visual Studioではこのプロジェクトの `solutions/src` に必要なファイルだけをリンク表示します。ここから編集するとお手本の実体が変わります。

## この段階で使うソース

- [src/Program.cs](../src/Program.cs)
- [../../KifuwarabeShogiMaple.Reference/src/ReferenceApplication.cs](../../../KifuwarabeShogiMaple.Reference/src/ReferenceApplication.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/DevelopmentCommands.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/DevelopmentCommands.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Examples/BoardText.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Examples/BoardText.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/BeginnerPawnExchangeRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/BeginnerPawnExchangeRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/BishopExchangeRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/BishopExchangeRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/ForcedMateInThreeRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/ForcedMateInThreeRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/FourReplyMateRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/FourReplyMateRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/LegalityRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/LegalityRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/NonPerpetualRepetitionRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/NonPerpetualRepetitionRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/QuietFourfoldRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/QuietFourfoldRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Regression/ThinkBudgetRegression.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Regression/ThinkBudgetRegression.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Research/AvoidPolicyResearch.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Research/AvoidPolicyResearch.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Research/BudgetResearch.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Research/BudgetResearch.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Development/Research/PerpetualResearch.cs](../../../KifuwarabeShogiMaple.Reference/src/Development/Research/PerpetualResearch.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step02_EmptyBoard/Board.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step02_EmptyBoard/Board.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step03_InitialPosition/InitialBoard.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step03_InitialPosition/InitialBoard.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step04_SfenBoard/SfenBoard.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Pieces.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.TimeLimit.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step08_RepetitionHistory/Position.History.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step08_RepetitionHistory/Position.History.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step01_Resign/ResignPolicy.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step01_Resign/ResignPolicy.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step06_RandomMove/RandomMovePolicy.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/Position.LearnedEvaluation.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/Position.LearnedEvaluation.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step11_Search/Position.Search.cs](../../../KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step11_Search/Position.Search.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Protocol/Step01_Resign/ResignUsiProgram.cs](../../../KifuwarabeShogiMaple.Reference/src/Protocol/Step01_Resign/ResignUsiProgram.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs](../../../KifuwarabeShogiMaple.Reference/src/Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Protocol/Step07_MaterialGain/MaterialGainUsiProgram.cs](../../../KifuwarabeShogiMaple.Reference/src/Protocol/Step07_MaterialGain/MaterialGainUsiProgram.cs)
- [../../KifuwarabeShogiMaple.Reference/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs](../../../KifuwarabeShogiMaple.Reference/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs)

[自分で書くstarterを開く](../Step12-Guide.md#タスク一覧を開いて始める)
