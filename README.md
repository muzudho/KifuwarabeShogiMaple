# KifuwarabeShogiMaple

C#と.NET 8で開発する、USI対応の将棋思考エンジンです。このリポジトリーではエンジン本体の改良、研究、検証、実戦用の配布を扱います。

宿題GUI・教材・スキルの網・学習用の配布と判定ツールは、[KifuwarabeShogiMapleHomework](https://github.com/muzudho/KifuwarabeShogiMapleHomework)へ移動しました。学習者の解答は引き続きKifuwarabeWCSC37側で管理します。

## エンジンを開発する

KifuwarabeShogiMaple.slnxは、エンジン本体のKifuwarabeShogiMapleだけを登録します。ソースはKifuwarabeShogiMaple/srcです。

```powershell
dotnet build KifuwarabeShogiMaple.slnx -c Release
dotnet run --project KifuwarabeShogiMaple -c Release
```

Engineは局面・合法手・評価・探索、ProtocolはUSI通信、Developmentは研究・回帰検査を担当します。ProtocolとDevelopmentがEngineを利用し、Engineからそれらを呼び出さない方針です。

| ファイル | 主な役割 |
| --- | --- |
| [Program.cs](KifuwarabeShogiMaple/src/Program.cs) | １つのアプリケーションの入口 |
| [Engine/Board.cs](KifuwarabeShogiMaple/src/Engine/Board.cs)・[Pieces.cs](KifuwarabeShogiMaple/src/Engine/Pieces.cs) | 盤・初期配置・SFENと、駒・指し手の型 |
| [Engine/Position.cs](KifuwarabeShogiMaple/src/Engine/Position.cs) | 局面の土台。移動・評価・履歴・探索は役割別のpartialファイルへ拡張 |
| [Engine/MovePolicy.cs](KifuwarabeShogiMaple/src/Engine/MovePolicy.cs) | 投了する土台へ、ランダム選択、駒得による絞り込みを積み重ねる |
| [Protocol/UsiProtocol.cs](KifuwarabeShogiMaple/src/Protocol/UsiProtocol.cs) | 共通のUSI通信と、局面・方策・探索の接続 |
| [Development/DevelopmentCommands.cs](KifuwarabeShogiMaple/src/Development/DevelopmentCommands.cs) | エンジンの研究・回帰検査 |

### 土台から育てる構成

学習段階の番号をフォルダー名やファイル名にせず、Engine・Protocol・Developmentという役割で整理します。盤とその読込はBoard.cs、着手方策はMovePolicy.csにまとめ、小さな学習用プログラムを別々に持ちません。

MovePolicy.csでは、ResignPolicyを土台にRandomMovePolicyが合法手の選択を追加し、MaterialGainPolicyが候補の絞り込みを追加します。実際のUSIのランダム選択も、この共通部品を使います。実戦用探索は同じ局面・合法手・駒得評価を使う拡張です。

部品の対応はコメントの固定ID `NODE[番号]` で示します。番号は学習順ではありません。[NODEの索引](docs/EngineNodes.md)から役割を選び、見本と模倣品で同じ部品をたどれます。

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
dotnet run --project KifuwarabeShogiMaple -c Release -- --avoid-policy train train-game.json artifacts/avoid-model.json artifacts/train-report.json
dotnet run --project KifuwarabeShogiMaple -c Release -- --avoid-policy evaluate test-game.json artifacts/avoid-model.json artifacts/test-report.json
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
