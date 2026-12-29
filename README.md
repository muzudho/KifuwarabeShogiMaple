# KifuwarabeShogiMaple

## 成長段階設計（Growth-Stage Design）

人間が小さな段階から真似できるよう、基盤と方策を「できるようになる順」に分けています。最初は [投了段階の案内](Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md) を開いてください。全段階の入口は [基礎レッスン一覧](Lessons000_Basic/README.md) です。盤面・探索・研究用フラグはこの段階のビルドに入りません。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign -c Release
```

| 通し番号 | 試す段階 | 実行するプロジェクト |
|---|---|---|
| 01 | USIで投了する | `KifuwarabeShogiMaple.Step01_Resign` |
| 02 | 空の盤を表示 | `KifuwarabeShogiMaple.Step02_EmptyBoard` |
| 03 | 平手初期配置を表示 | `KifuwarabeShogiMaple.Step03_InitialPosition` |
| 04 | SFENの配置を表示 | `KifuwarabeShogiMaple.Step04_SfenBoard` |
| 05 | 合法手を一覧表示 | `KifuwarabeShogiMaple.Step05_LegalMove` |
| 06 | 合法手からランダムに指す | `KifuwarabeShogiMaple.Step06_RandomMove` |
| 07 | 駒得で候補を絞って指す | `KifuwarabeShogiMaple.Step07_MaterialGain` |
| 08 | 局面履歴と出現回数を表示 | `KifuwarabeShogiMaple.Step08_RepetitionHistory` |
| 09 | 絞り込んだ候補を表示 | `KifuwarabeShogiMaple.Step09_PracticeOptions` |
| 10 | モデルで各候補を評価 | `KifuwarabeShogiMaple.Step10_LearnedEvaluation` |
| 11 | 探索結果を表示 | `KifuwarabeShogiMaple.Step11_Search` |
| 12 | 実戦用USIエンジン | `KifuwarabeShogiMaple.Step12_CurrentEngine` |

番号はFoundation・Policy・Protocolで共通です。同じ番号は同じ段階を指し、08～12も全体の続きとして採番しています。

全12プロジェクトは、学習用の固定名フォルダー `Lessons000_Basic/` にまとめています。このフォルダーは思考エンジン本体の実行には不要で、`KifuwarabeShogiMaple.Reference` 単体でビルド・実行できます。ソリューション上でも同名のフォルダーで表示します。000はグループ番号です。将来 `Lessons100_Tactics` などを足す場合も、現在のグループ名や子プロジェクト番号を変える必要はありません。

命名、段階ごとの依存関係、試し方は [成長段階設計](docs/GrowthStageDesign.md) にまとめています。ソリューションは１つで、各入口が必要な共通ソースだけを組み込む構成です。共有ソースの実体と通常の実戦用起動は、固定名の `KifuwarabeShogiMaple.Reference` プロジェクトです。Step12も学習用の入口として残しています。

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

C# の共有ソースは、リポジトリーのルートから見て `KifuwarabeShogiMaple.Reference/src/` にまとめています。各Stepには自分の `src/Program.cs` があり、必要な共有ファイルを `solutions/src/` 配下のリンクとして表示します。学習は各Stepの `StepNN-Guide.md` から始めます。準備・タスク一覧・課題・実装順・判定をこの１冊にまとめています。解答例への案内は `solutions/StepNN-Solution.md` です。表示先は `.csproj` の `Link` メタデータで指定し、ソースをコピーしません。最初のUSI通信をお手本にするときは、`KifuwarabeShogiMaple.Reference/src/Protocol/Step01_Resign/ResignUsiProgram.cs` から読み進めてください。

`Engine/` は一手を選ぶ本体、`Protocol/` はUSI通信、`Development/` は研究・検証の道具です。`Protocol` と `Development` が `Engine` を利用し、`Engine` からそれらを呼び出さない方針です。

`Engine/Foundation/` と `Engine/Policy/` の下に成長段階ごとのフォルダーを置きます。初期段階は後のファイルなしでビルドでき、RandomMovePolicyはResignPolicyの選択を、MaterialGainPolicyはRandomMovePolicyの候補一覧をオーバーライドします。既存の実戦用Positionは `partial` で後の機能を追加しています。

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

ソリューションはルートに、お手本のプロジェクトファイルと `src/` は `KifuwarabeShogiMaple.Reference/` フォルダーにあります。ビルド・起動・配布用スクリプトは、これまでどおりルートから実行できます。

```text
KifuwarabeShogiMaple.slnx
KifuwarabeShogiMaple.Reference/
  KifuwarabeShogiMaple.Reference.csproj
  src/                         共有ソースの実体
Lessons000_Basic/
  KifuwarabeShogiMaple.Step01_Resign/
  KifuwarabeShogiMaple.Step02_EmptyBoard/
  KifuwarabeShogiMaple.Step03_InitialPosition/
  KifuwarabeShogiMaple.Step04_SfenBoard/
  KifuwarabeShogiMaple.Step05_LegalMove/
  KifuwarabeShogiMaple.Step06_RandomMove/
  KifuwarabeShogiMaple.Step07_MaterialGain/
  KifuwarabeShogiMaple.Step08_RepetitionHistory/
  KifuwarabeShogiMaple.Step09_PracticeOptions/
  KifuwarabeShogiMaple.Step10_LearnedEvaluation/
  KifuwarabeShogiMaple.Step11_Search/
  KifuwarabeShogiMaple.Step12_CurrentEngine/
```

書式は `.editorconfig` に指定しています。C#ソースの空白・改行をそろえるときは `dotnet format whitespace KifuwarabeShogiMaple.Reference/src --folder` を使います。

```powershell
dotnet build -c Release
dotnet run --project KifuwarabeShogiMaple.Reference -c Release --no-build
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
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine -c Release -- --avoid-policy train train-game.json artifacts/avoid-model.json artifacts/train-report.json
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine -c Release -- --avoid-policy evaluate test-game.json artifacts/avoid-model.json artifacts/test-report.json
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

## 自分で作ったプログラムの動作確認

`Scripts/Check-Exercise.py` で段階番号と自分のビルド済みファイルを指定します。

```powershell
python Scripts/Check-Exercise.py --step 1 --target "D:/work/MyEngine/bin/Release/net8.0/MyEngine.dll"
```

`.exe` も指定できます。段階は1〜12です。確認対象のファイルを起動して入力と出力を比べ、PASSまたはFAILと確認内容を表示します。内部クラス名や実装方法は問いません。表示形式・既定の入力例は各課題の説明に合わせます。自分のプログラムのビルドは先に済ませてください。

01〜11はお手本用の `Test-GrowthStages.py` と共通の `growth_stage_checks.py` を使い、12は `Test-Usi.py` の通信確認を使います。12では自作エンジンの名前を自由にできます。10の説明用モデルは実行ファイルの隣の `ExampleData/sample-policy.json` に置きます。チェックは対象実行ファイルのフォルダーを作業ディレクトリーにします。

`--probe-*` は特定の内部実装に結びついた回帰検査なので、自作の解答には要求しません。解答にテストコードをコピーせず、外から起動する確認を利用できます。PASSは用意した例を通過した意味で、あらゆる局面の正しさや完成度の百分率ではありません。

## 必要なヒントだけ読む

各Stepの `hints/StepNN-Hints.md` にヒント一覧があります。`hint01.md`、`hint02.md`、…を別ファイルにして、必要なところだけ読めるようにしています。前半では使えるクラス・メソッドや戻り値、後半では処理の分け方や注意点を説明します。完成したソースは `solutions` の解答例で確認します。

「課題 → 必要なヒント → 自分で実装 → 動作確認 → 解答例との比較」の順で進められます。入口は各課題の「困ったとき・作り終えたとき」または基礎レッスン一覧のヒント欄です。

## クラスの形を用意したstarter

各レッスンの `starter/` に、編集用プロジェクト・フォルダー・クラス・メソッドのひな形を置いています。入口と型宣言は記入済みで、今回実装するメソッドに `TODO` と `NotImplementedException` があります。ひな形のままビルドできることと、課題が完成していることは別です。

各starterのREADMEに、編集するファイルとメソッド、ビルド方法、動作確認用のDLLパスを記しています。前の段階の部品は、その段階のstarterへリンクします。お手本の完成コードに自動で戻したり、前の解答をコピーで上書きしたりしません。確認用・研究用の補助コードは記入済みです。

ソリューションは１つのまま、学習用の解答例12プロジェクトとstarter12プロジェクトを区別して表示します。Referenceを含めて25プロジェクトです。`Reference` はstarterへ依存せず、単体でビルド・実行できます。

## 作業用starterを安全に書き出す

各課題の冒頭に事前準備のコマンドを置いています。`Scripts/Deploy-Starter.py` は確認後、`--apply` で作業先へ反映します。全段階で同じ `--solution-directory` と `--project-name` を指定し、実装は１つの `src/`、段階別の問題文・ヒントと共通srcへのリンクは `studies/StepNN/` に集めます。自作コードを保持して部品を追加し、衝突時は止まります。[詳しい使い方](docs/StarterExport.md)を参照してください。
作業先は `lesson-workspace.local.json` に保存し、`python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1` のように実行できます。段階番号だけを変えて、同じ設定で続けられます。
