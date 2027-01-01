# エンジンの部品と固定NODE

NODE番号は部品を対応付ける固定IDです。学習順・ファイル番号・未完了作業の印ではありません。ソース中の `// NODE[番号]: 役割` を検索して、その部品へ移動します。

見本の楓と学習者の楓´では同じ役割に同じ番号を使います。学習する前提や問題文はKifuwarabeShogiMapleHomework側で管理し、本体を課題番号で分割しません。

| NODE | 役割 | ソース |
| --- | --- | --- |
| `NODE[1]` | 盤の格納 | [Engine/Board.cs](../KifuwarabeShogiMaple/src/Engine/Board.cs) |
| `NODE[2]` | 平手初期配置 | [Engine/Board.cs](../KifuwarabeShogiMaple/src/Engine/Board.cs) |
| `NODE[3]` | SFENの盤面読込 | [Engine/Board.cs](../KifuwarabeShogiMaple/src/Engine/Board.cs) |
| `NODE[4]` | 駒と指し手の型 | [Engine/Pieces.cs](../KifuwarabeShogiMaple/src/Engine/Pieces.cs) |
| `NODE[5]` | 局面の土台 | [Engine/Position.cs](../KifuwarabeShogiMaple/src/Engine/Position.cs) |
| `NODE[6]` | 移動・王手・合法手生成 | [Engine/Position.MoveGeneration.cs](../KifuwarabeShogiMaple/src/Engine/Position.MoveGeneration.cs) |
| `NODE[7]` | 投了する着手方策の土台 | [Engine/MovePolicy.cs](../KifuwarabeShogiMaple/src/Engine/MovePolicy.cs) |
| `NODE[8]` | 合法手からのランダム選択 | [Engine/MovePolicy.cs](../KifuwarabeShogiMaple/src/Engine/MovePolicy.cs) |
| `NODE[9]` | 駒得で候補を絞る拡張 | [Engine/MovePolicy.cs](../KifuwarabeShogiMaple/src/Engine/MovePolicy.cs) |
| `NODE[10]` | 駒の価値と駒得評価 | [Engine/Position.Evaluation.cs](../KifuwarabeShogiMaple/src/Engine/Position.Evaluation.cs) |
| `NODE[11]` | 学習用の特徴抽出 | [Engine/Position.Evaluation.cs](../KifuwarabeShogiMaple/src/Engine/Position.Evaluation.cs) |
| `NODE[12]` | 学習済み重みの候補評価 | [Engine/AvoidPolicy.cs](../KifuwarabeShogiMaple/src/Engine/AvoidPolicy.cs) |
| `NODE[13]` | 局面履歴と繰り返し | [Engine/Position.History.cs](../KifuwarabeShogiMaple/src/Engine/Position.History.cs) |
| `NODE[14]` | 候補を絞る作戦 | [Engine/Position.Practice.cs](../KifuwarabeShogiMaple/src/Engine/Position.Practice.cs) |
| `NODE[15]` | 先読みする探索 | [Engine/Position.Search.cs](../KifuwarabeShogiMaple/src/Engine/Position.Search.cs) |
| `NODE[16]` | 探索期限の確認 | [Engine/Position.cs](../KifuwarabeShogiMaple/src/Engine/Position.cs) |
| `NODE[17]` | USI通信 | [Protocol/UsiProtocol.cs](../KifuwarabeShogiMaple/src/Protocol/UsiProtocol.cs) |
| `NODE[18]` | 起動処理 | [Program.cs](../KifuwarabeShogiMaple/src/Program.cs) |
| `NODE[19]` | 研究・回帰検査の入口 | [Development/DevelopmentCommands.cs](../KifuwarabeShogiMaple/src/Development/DevelopmentCommands.cs) |

## 土台へ機能を積み重ねる

MovePolicy.csでは、ResignPolicyを土台にRandomMovePolicyが合法手の選択を加え、MaterialGainPolicyが候補の絞り込みを加えます。派生側が土台の処理を使い、投了・合法手列挙・乱数選択を複製しません。ResignPolicyは投了応答だけを持つ小さな土台です。局面と合法手はRandomMovePolicyで追加します。

USI通信はUsiProtocol.csだけです。実際のrandom-moveオプションも同じRandomMovePolicyを使います。通信側で履歴や作戦によって用意した候補は、そのまま方策へ渡します。駒得方策にも同じ候補を渡せるので、選択部分を育てても通信や局面を作り直す必要はありません。

実戦用の探索は、同じPositionの合法手生成・局面更新・駒得評価を使って先読みします。高度な探索や研究を削除して初期版へ戻すのではなく、基本の部品から拡張先をたどれる構成です。

Board.csは盤・初期配置・SFEN読込を、Pieces.csは駒と指し手の型をまとめます。Positionの大きな処理は役割ごとのpartialファイルへ置きます。小さな起動ラッパーや未使用の学習用通信プログラムは持ちません。

## 改善を続けるときの約束

- 同じ役割の処理を改善・移動しても番号を変えません。番号を並べ替えず、既存番号を別の役割へ再利用しません。
- 新しい役割は未使用の番号を追加します。削除する役割の番号は欠番として記録します。
- 分割・統合するときは既存NODEの役割を明記し、宿題側の参照を確認します。学習者のコードを自動で書き換えません。
- 定期的なエンジン改善も、この索引とアンカーを保ちながら行います。NODEの追加だけを棋力向上とは扱いません。

```powershell
python Scripts/Test-EngineStructure.py
dotnet run --project KifuwarabeShogiMaple -c Release -- --probe-move-policies
```
