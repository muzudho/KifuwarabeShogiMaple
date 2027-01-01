# KifuwarabeShogiMaple

C#と.NET 8で開発する、USI対応の将棋思考エンジンです。このリポジトリーではエンジン本体の改良、研究、検証、実戦用の配布を扱います。

宿題GUI・教材・スキルの網・学習用の配布と判定ツールは、[KifuwarabeShogiMapleHomework](https://github.com/muzudho/KifuwarabeShogiMapleHomework)へ移動しました。学習者の解答は引き続きKifuwarabeWCSC37側で管理します。

## エンジンを開発する

KifuwarabeShogiMaple.slnxは、エンジン本体のKifuwarabeShogiMaple.Referenceだけを登録します。ソースはKifuwarabeShogiMaple.Reference/srcです。

```powershell
dotnet build KifuwarabeShogiMaple.slnx -c Release
dotnet run --project KifuwarabeShogiMaple.Reference -c Release
```

Engineは局面・合法手・評価・探索、ProtocolはUSI通信、Developmentは研究・回帰検査を担当します。ProtocolとDevelopmentがEngineを利用し、Engineからそれらを呼び出さない方針です。

| ファイル | 主な役割 |
|---|---|
| [KifuwarabeShogiMaple.Reference/src/Program.cs](KifuwarabeShogiMaple.Reference/src/Program.cs) | Referenceを開始する１行の入口 |
| [KifuwarabeShogiMaple.Reference/src/ReferenceApplication.cs](KifuwarabeShogiMaple.Reference/src/ReferenceApplication.cs) | 研究用コマンドか USI 通信か、起動先を選ぶ |
| [KifuwarabeShogiMaple.Reference/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs](KifuwarabeShogiMaple.Reference/src/Protocol/Step12_CurrentEngine/UsiProtocol.cs) | USI コマンドの受付と応答 |
| [KifuwarabeShogiMaple.Reference/src/Development/DevelopmentCommands.cs](KifuwarabeShogiMaple.Reference/src/Development/DevelopmentCommands.cs) | 研究・検証用のコマンドライン引数 |
| [KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.cs](KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.cs) | 盤面・持ち駒・手番と、局面の読み込み |
| [KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs](KifuwarabeShogiMaple.Reference/src/Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs) | 合法手生成と、指した後の局面 |
| [KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs](KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step07_MaterialGain/Position.Material.cs) | 駒の点数による評価 |
| [KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step11_Search/Position.Search.cs](KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step11_Search/Position.Search.cs) | 候補を調べて一手を選ぶ |
| [KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs](KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs) | 初歩的な指し手の選択方針 |
| [KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs](KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs) | 学習済みモデルの読込と、対局中の候補評価 |
| [KifuwarabeShogiMaple.Reference/src/Development/Research/AvoidPolicyResearch.cs](KifuwarabeShogiMaple.Reference/src/Development/Research/AvoidPolicyResearch.cs) | 棋譜からの学習・評価とレポート出力 |
| [KifuwarabeShogiMaple.Reference/src/Development/Research/BudgetResearch.cs](KifuwarabeShogiMaple.Reference/src/Development/Research/BudgetResearch.cs) | 当然予算法の探索比較 |
| [KifuwarabeShogiMaple.Reference/src/Development/Research/PerpetualResearch.cs](KifuwarabeShogiMaple.Reference/src/Development/Research/PerpetualResearch.cs) | 連続王手の研究・検証 |
| `KifuwarabeShogiMaple.Reference/src/Development/Regression/*Regression.cs` | 特定の局面で、修正後も期待する動作をするかの検査 |

## Windows 用の配布版

[GitHub Releases](https://github.com/muzudho/KifuwarabeShogiMaple/releases) から `KifuwarabeShogiMaple-v0.1.0-win-x64.zip` をダウンロードし、すべて解凍してください。
.NET ランタイムを同梱しているため、利用時に SDK やランタイムを別途インストールする必要はありません。
ZIP 内の DLL などは削除せず、`KifuwarabeShogiMaple.exe` と一緒に置いてください。

ゲームオアシスの共通エンジン登録対応版では、［エンジン登録］でこの `.exe` を選び、名前と作業フォルダー（解凍先）を設定して保存します。引数は空欄で構いません。
登録は実行ファイルの保存だけで、GTP/USI の判別は行いません。実際の対局には USI 対応のロビー・コネクターが必要です。
公開済みゲームオアシス v4.3.1 には、共通エンジン登録の変更はまだ含まれていません。

## 指さない手の学習・評価（研究用）

`initialSfen`（省略時は平手初期局面）と USI 文字列配列 `moves` を持つ JSON 棋譜を使います。`Analyse-Game.py` の出力も使用できます。

```powershell
dotnet run --project KifuwarabeShogiMaple.Reference -c Release -- --avoid-policy train train-game.json artifacts/avoid-model.json artifacts/train-report.json
dotnet run --project KifuwarabeShogiMaple.Reference -c Release -- --avoid-policy evaluate test-game.json artifacts/avoid-model.json artifacts/test-report.json
```

合法手を推定着手確率の低い順に並べ、実着手までの連続的中数 `correctPrefix` を記録します。同点内の期待順位 `tieAdjustedPrefix` を `(合法手数-1)` で割った `meanExclusionFraction` はランダム順位で0.5、良い順位ほど1に近くなります。合法手が一つの局面は平均から除きます。`notPlayedProbability` は軽量softmaxモデルの推定で、実測の的中率や安全性の保証ではありません。

学習は各局面の予測後に行います。評価は重みを固定します。学習・評価の棋譜は対局単位で分け、同じ棋譜や同一対局のコピーを両方に入れないでください。相手側だけを調べる場合はレポートの `side` で集計します。駒種、移動先・移動元（先後正規化）、捕獲、成り、駒打ち、王手を学習し、深い狙いの理解は未実装です。

USI の `setoption name AvoidPolicyFile value <モデルJSONのパス>` で自分の着手にも使用します。最有力手との推定確率比の対数に20を掛け、最大100cpの減点として根の評価へ足します。候補は削除せず、詰みの評価を優先し、時間切れは従来の合法手へ退避します。未設定なら従来の選択です。これは模倣に基づく候補評価で、棋力改善は未検証です。Floodgate目標R2000への効果は別途対局で評価します。

```powershell
python Scripts/Test-AvoidPolicy.py dotnet artifacts/avoid-policy-check/KifuwarabeShogiMaple.dll
```

## 配布物の生成と確認

```powershell
./Scripts/Publish-Engine.ps1
python ./Scripts/Test-Usi.py ./artifacts/KifuwarabeShogiMaple-v0.1.0-win-x64/KifuwarabeShogiMaple.exe
```

配布物と SHA-256 は `artifacts` に作成します。個人メモやローカル設定は含めません。

## Engine Switching（開発・実戦運用）

現在のローカル配置は `D:/Projects/KifuwarabeShogiMapleBots/engine/KifuwarabeShogiMaple.exe` を共有し、対局者ごとの思考オプションで指し方を変えます。更新は隣接する OasisShogi の `scripts/Publish-CommonEngines.ps1` を使用します。旧 `EngineSlot` と切替ラッパーは現行の登録では使用しません。`Scripts/Run-Practice.ps1 -ValidateOnly` で、対外接続せず旧対局スクリプトのエンジン設定を確認できます。詳細は OasisShogi の `docs/CommonEngines.md` を参照してください。

## 2026-12-03 の研究版

公開済み v0.1.1 の観測用更新と、この作業木の試験候補は区別します。現在の研究コードは相手の合法応手を一手読み、全候補の評価が完了した場合だけ深さ２の結果を採用します。葉で自玉の詰みが確認できた場合は通常の駒収支へ丸めません。探索上限は200msで、短いUSI時計を優先し、期限切れでは保持した合法候補へ戻ります。深い詰みや棋力改善を保証するものではありません。

配布先・要求・実戦採用・DLL SHAは `docs-internal/research-state.json` と `docs-internal/ResearchCycle.md` を参照してください。USIの表示版名だけから、試験候補と公開済み版を同一と判断しないでください。
