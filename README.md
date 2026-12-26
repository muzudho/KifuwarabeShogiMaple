# KifuwarabeShogiMaple

研究用の「当然予算法」（A200 / A′300 / 変更版B300）の比較コマンドと検証結果は [docs-internal/ObviousBudgetMethod.md](docs-internal/ObviousBudgetMethod.md) を参照してください。実戦版への採用とは分けて記録しています。

きふわらべ Maple は、C# と .NET 8 で作る将棋の USI 思考エンジンです。ノート PC 上での開発を前提とし、初期版は駒の損得と王手を評価して１手を選びます。学習モデル、GPU、外部 DLL は不要です。

## Windows 用の配布版

[GitHub Releases](https://github.com/muzudho/KifuwarabeShogiMaple/releases) から `KifuwarabeShogiMaple-v0.1.0-win-x64.zip` をダウンロードし、すべて解凍してください。
.NET ランタイムを同梱しているため、利用時に SDK やランタイムを別途インストールする必要はありません。
ZIP 内の DLL などは削除せず、`KifuwarabeShogiMaple.exe` と一緒に置いてください。

ゲームオアシスの共通エンジン登録対応版では、［エンジン登録］でこの `.exe` を選び、名前と作業フォルダー（解凍先）を設定して保存します。引数は空欄で構いません。
登録は実行ファイルの保存だけで、GTP/USI の判別は行いません。実際の対局には USI 対応のロビー・コネクターが必要です。
公開済みゲームオアシス v4.3.1 には、共通エンジン登録の変更はまだ含まれていません。

## 開発時の起動

### メープルとメープルダッシュ

AIが開発する「きふわらべ将棋メープル」を、人間が読み、真似し、改良して「きふわらべ将棋メープルダッシュ」を作る。そこで見つかった分かりにくさや工夫をメープルへ戻し、人間とAIの両方が学べるように開発を繰り返します。

メープルのコードは、処理を追いやすいように改行とインデントをそろえます。コードの見た目を整理する変更と、指し手の選択を変える変更は、それぞれ検証できる形で進めます。

### ソースコードの入口

C# のソースコードは、リポジトリーのルートから見て `KifuwarabeShogiMaple/src/` にまとめています。`Program.cs` は起動先を選ぶ短い入口です。USI通信をお手本にするときは、`KifuwarabeShogiMaple/src/Protocol/UsiProtocol.cs` から読み進めてください。研究・検証用のコマンドライン引数は `Development/DevelopmentCommands.cs` に分けています。

`Engine/` は一手を選ぶ本体、`Protocol/` はUSI通信、`Development/` は研究・検証の道具です。`Protocol` と `Development` が `Engine` を利用し、`Engine` からそれらを呼び出さない方針です。

`Engine/Foundation/` は盤面・駒・合法手・局面履歴・時間制限を扱う基盤、`Engine/Policy/` は評価・探索・候補選択の方策です。基盤は方策の型や設定を参照せず、方策から基盤を利用します。`Position` は既存の呼び出しを保つため `partial` でファイルを分けています。この分割は責務を表すもので、方策ごとの継承・オーバーライドによる段階構成はまだ導入していません。

| ファイル | 主な役割 |
|---|---|
| [KifuwarabeShogiMaple/src/Program.cs](KifuwarabeShogiMaple/src/Program.cs) | 研究用コマンドか USI 通信か、起動先を選ぶ |
| [KifuwarabeShogiMaple/src/Protocol/UsiProtocol.cs](KifuwarabeShogiMaple/src/Protocol/UsiProtocol.cs) | USI コマンドの受付と応答 |
| [KifuwarabeShogiMaple/src/Development/DevelopmentCommands.cs](KifuwarabeShogiMaple/src/Development/DevelopmentCommands.cs) | 研究・検証用のコマンドライン引数 |
| [KifuwarabeShogiMaple/src/Engine/Foundation/Position.cs](KifuwarabeShogiMaple/src/Engine/Foundation/Position.cs) | 盤面・持ち駒・手番と、局面の読み込み |
| [KifuwarabeShogiMaple/src/Engine/Foundation/Position.LegalMoves.cs](KifuwarabeShogiMaple/src/Engine/Foundation/Position.LegalMoves.cs) | 合法手生成と、指した後の局面 |
| [KifuwarabeShogiMaple/src/Engine/Policy/Position.Evaluation.cs](KifuwarabeShogiMaple/src/Engine/Policy/Position.Evaluation.cs) | 駒の点数や、学習済みモデルに使う特徴 |
| [KifuwarabeShogiMaple/src/Engine/Policy/Position.Search.cs](KifuwarabeShogiMaple/src/Engine/Policy/Position.Search.cs) | 候補を調べて一手を選ぶ |
| [KifuwarabeShogiMaple/src/Engine/Policy/BeginnerStrategies.cs](KifuwarabeShogiMaple/src/Engine/Policy/BeginnerStrategies.cs) | 初歩的な指し手の選択方針 |
| [KifuwarabeShogiMaple/src/Engine/Policy/AvoidPolicy.cs](KifuwarabeShogiMaple/src/Engine/Policy/AvoidPolicy.cs) | 学習済みモデルの読込と、対局中の候補評価 |
| [KifuwarabeShogiMaple/src/Development/Research/AvoidPolicyResearch.cs](KifuwarabeShogiMaple/src/Development/Research/AvoidPolicyResearch.cs) | 棋譜からの学習・評価とレポート出力 |
| [KifuwarabeShogiMaple/src/Development/Research/BudgetResearch.cs](KifuwarabeShogiMaple/src/Development/Research/BudgetResearch.cs) | 当然予算法の探索比較 |
| [KifuwarabeShogiMaple/src/Development/Research/PerpetualResearch.cs](KifuwarabeShogiMaple/src/Development/Research/PerpetualResearch.cs) | 連続王手の研究・検証 |
| `KifuwarabeShogiMaple/src/Development/Regression/*Regression.cs` | 特定の局面で、修正後も期待する動作をするかの検査 |

ソリューションはルートに、プロジェクトファイルと `src/` は `KifuwarabeShogiMaple/` フォルダーにあります。ビルド・起動・配布用スクリプトは、これまでどおりルートから実行できます。

```text
KifuwarabeShogiMaple.slnx
KifuwarabeShogiMaple/
  KifuwarabeShogiMaple.csproj
  src/
    Program.cs
    Engine/
      Foundation/
      Policy/
    Protocol/
    Development/
      DevelopmentCommands.cs
      Research/
      Regression/
  bin/
  obj/
```

書式は `.editorconfig` に指定しています。C#ソースの空白・改行をそろえるときは `dotnet format whitespace KifuwarabeShogiMaple/src --folder` を使います。

```powershell
dotnet build -c Release
dotnet run --project KifuwarabeShogiMaple -c Release --no-build
```

USI 対応 GUI には、Release 出力の実行ファイルを登録します。端末からは次のコマンドで動作を確認できます。

```text
usi
isready
usinewgame
position startpos moves 7g7f 3c3d
go
quit
```

初期版は `position startpos` と `position sfen` から局面を読み、成り、駒打ち、自玉の安全、二歩、打ち歩詰めを考慮して `bestmove` を返します。先読み、持ち時間の配分、千日手・入玉の判定、詰将棋探索は今後の実装項目です。

GUI と対局の進行は OasisShogi が担当します。両プロジェクトの接続には USI を使います。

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

表示名は Kifuwarabe Shogi Maple Engine Switching。GameOasis.Shared/EngineSwitching を使う USI ラッパーを OasisShogi リポジトリーの OasisShogi.Tools.UsiEngineSwitch に実装しています。１～９系を設定でき、EngineSlot=auto は最初の isready で次局要求を採用します。配布は Scripts/EngineSwitching.ps1、対局は Scripts/Run-Practice.ps1、詳細は docs-internal/ResearchCycle.md を参照してください。v0.1.1 は USI info の観測用更新で、まだ GitHub Release ではありません。


## 2026-12-03 の研究版

公開済み v0.1.1 の観測用更新と、この作業木の試験候補は区別します。現在の研究コードは相手の合法応手を一手読み、全候補の評価が完了した場合だけ深さ２の結果を採用します。葉で自玉の詰みが確認できた場合は通常の駒収支へ丸めません。探索上限は200msで、短いUSI時計を優先し、期限切れでは保持した合法候補へ戻ります。深い詰みや棋力改善を保証するものではありません。

配布先・要求・実戦採用・DLL SHAは `docs-internal/research-state.json` と `docs-internal/ResearchCycle.md` を参照してください。USIの表示版名だけから、試験候補と公開済み版を同一と判断しないでください。
