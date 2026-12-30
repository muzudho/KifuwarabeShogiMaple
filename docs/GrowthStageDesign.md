# 成長段階設計（Growth-Stage Design）

このリポジトリーで採用した設計手法の呼称です。アピール文書でもこの名称を使います。

読者には今の段階で必要なコードだけを見せます。設計者は先の段階を試作してから境界を決めますが、前の段階へ未来用の設定フラグや研究コードを持ち込みません。各段階は、その後のソースをコンパイル対象に含めずに実行できます。

## 名前を変えずに増やせるグループ

学習用プロジェクトは固定名の `Lessons000_Basic/` にまとめます。このフォルダーは思考エンジン本体のビルド・実行には不要です。`KifuwarabeShogiMaple.Reference` は単体でビルド・実行でき、レッスン側のファイルへ依存しません。ソリューション上でも同名のフォルダーにまとめています。000はグループを識別する番号で、実行する成長段階ではありません。現在は子プロジェクト01〜12をすべて用意しています。

将来は `Lessons100_Tactics` などの別グループを追加できます。`Step01_to_12_Basic` のような現在の範囲を名前に含めないため、段階が増えても既存グループを改名する必要がありません。子プロジェクトと共有ソースのStep01〜Step12という番号はそのままです。

## 全体の通し番号

段階番号はFoundation・Policy・Protocolで共通です。同じ番号は必ず同じ成長段階を指します。例えばPolicyとProtocolの `Step01_Resign` は、どちらも「投了する」の段階です。責務が分かれているため置き場所は２つですが、別の段階ではありません。

| 番号 | 成長段階 | 置き場所 | 試すプロジェクト |
|---|---|---|---|
| 01 | 投了する | Policy・Protocol / `Step01_Resign` | `KifuwarabeShogiMaple.Step01_Resign` |
| 02 | 空の盤を持つ | Foundation / `Step02_EmptyBoard` | `KifuwarabeShogiMaple.Step02_EmptyBoard` |
| 03 | 平手初期配置を置く | Foundation / `Step03_InitialPosition` | `KifuwarabeShogiMaple.Step03_InitialPosition` |
| 04 | SFENの駒配置を読む | Foundation / `Step04_SfenBoard` | `KifuwarabeShogiMaple.Step04_SfenBoard` |
| 05 | 合法手を生成する | Foundation / `Step05_LegalPosition` | `KifuwarabeShogiMaple.Step05_LegalMove` |
| 06 | ランダムに指す | Policy・Protocol / `Step06_RandomMove` | `KifuwarabeShogiMaple.Step06_RandomMove` |
| 07 | 駒得で候補を絞る | Policy・Protocol / `Step07_MaterialGain` | `KifuwarabeShogiMaple.Step07_MaterialGain` |
| 08 | 局面履歴を記録する | Foundation / `Step08_RepetitionHistory` | `KifuwarabeShogiMaple.Step08_RepetitionHistory` |
| 09 | 初歩的な選択の工夫を加える | Policy / `Step09_PracticeOptions` | `KifuwarabeShogiMaple.Step09_PracticeOptions` |
| 10 | 学習済みモデルで評価する | Policy / `Step10_LearnedEvaluation` | `KifuwarabeShogiMaple.Step10_LearnedEvaluation` |
| 11 | 応手や詰みを調べる | Policy / `Step11_Search` | `KifuwarabeShogiMaple.Step11_Search` |
| 12 | 実戦用のUSI機能を揃える | Protocol / `Step12_CurrentEngine` | `KifuwarabeShogiMaple.Step12_CurrentEngine` |

これは読む順番です。後の番号がすべての先行段階へ依存するという意味ではありません。必要な土台と上乗せする方策の依存関係は、下の表で別に示します。実行用プロジェクト名にも同じ通し番号を付けます。実戦用の出力名は `KifuwarabeShogiMaple.exe` / `.dll` に固定しています。

## 課題文から始める

[基礎レッスン一覧](../Lessons000_Basic/README.md) から各Stepの `StepNN-Guide.md` を開きます。Guideには準備・タスク一覧・目標・使える土台・実装する動作・実装順・完成の確かめ方を記し、答えのコードを逐行指定しません。自分の作業用プロジェクトで実装し、必要になったら `solutions/StepNN-Solution.md` から解答例を開いて比較します。

`Reference` はお手本という役割を表す固定名です。共有ソースは `Reference/src` に保ち、解答例はその実体へのリンクです。リンク先を編集すればお手本自体が変わるので、自分の解答を書く場所と区別します。各Stepの `src/Program.cs` は動作確認用の実行入口です。

## 最初に実行するもの

すべてリポジトリーのルートで実行します。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign -c Release
```

このプロジェクトの `src/Program.cs` は `new ResignUsiProgram().Run();` の１行です。最初に読む共有ソースは次の２つだけです。

- `KifuwarabeShogiMaple.Reference/src/Protocol/Step01_Resign/ResignUsiProgram.cs`
- `KifuwarabeShogiMaple.Reference/src/Engine/Policy/Step01_Resign/ResignPolicy.cs`

`usi`、`isready`、`position startpos`、`go`、`quit` を入力すると、接続確認から `bestmove resign` までを追えます。盤面を解釈せず、探索も研究用オプションも読み込みません。最初の段階は通常の `go` を使う投了用プログラムです。長考・先読みの保留や実戦用オプションは後の実戦用段階で扱います。

## 基盤の成長

| 段階 | できること | 必要な先行段階 |
|---|---|---|
| `Step02_EmptyBoard` | ９×９の空の盤を持つ | なし |
| `Step03_InitialPosition` | 平手初期配置を置く | EmptyBoard |
| `Step04_SfenBoard` | SFENの駒配置を読む | EmptyBoard |
| `Step05_LegalPosition` | 手番・持ち駒・着手を扱い、合法手を生成する | EmptyBoard、InitialPosition、SfenBoard |
| `Step08_RepetitionHistory` | 局面をたどった履歴を記録する | LegalPosition |

番号は読む順番です。InitialPositionはSFENを知らず、SfenBoardもInitialPositionを使う必要はありません。盤には駒記号を置くまでとし、駒のルールはLegalPositionで初めて登場します。SFEN配置だけの表示では玉がない空の盤も許容し、対局用のPositionへ変換するときに両玉などを検証します。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step02_EmptyBoard -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step03_InitialPosition -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step04_SfenBoard -c Release -- "4k4/9/9/9/4+P4/9/9/9/4K4"
```

盤を文字で表示する処理は `Development/Examples/BoardText.cs` に置き、USIの標準出力には混ぜません。これらは昔のエンジンのコピーではなく、実戦用Positionの初期配置とSFEN読込にも使う共通の積み木です。

05は指定局面の合法手を一手ずつ表示します。08は履歴の各時点で、同じ局面が何回現れたかを表示します。省略時の08の例は、２つの玉が移動して元の局面へ戻るものです。履歴の番号はその入力の先頭を0とします。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step05_LegalMove -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step08_RepetitionHistory -c Release
```

05と08は、第１引数に `"startpos moves 7g7f 3c3d"` のような局面指定を渡せます。

## 方策の成長

| 段階 | 今回加わるもの | 必要な基盤・方策 |
|---|---|---|
| `Step01_Resign` | 投了を返す | なし |
| `Step06_RandomMove` | 合法手から１つ選ぶ | LegalPosition、Resign |
| `Step07_MaterialGain` | 駒得の点数が最大の候補へ絞る | RandomMove |
| `Step09_PracticeOptions` | 初歩的な候補選択の工夫 | LegalPosition、駒の点数 |
| `Step10_LearnedEvaluation` | 学習済みモデルで候補を評価する | LegalPosition |
| `Step11_Search` | 応手や詰みを調べる既存の実戦用選択 | 前段の評価・工夫、RepetitionHistory |

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step06_RandomMove -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step07_MaterialGain -c Release
```

`RandomMovePolicy : ResignPolicy` は「一手を選ぶ」を上書きします。合法手がないときは土台の投了へ戻ります。`MaterialGainPolicy : RandomMovePolicy` は「候補の一覧」だけを上書きし、同点候補からのランダム選択は下の段階へ任せます。これが上乗せする方策（副木）です。

MaterialGainを使わずRandomMoveを起動すれば、盤面やUSI受付を書き直さずに駒得の判断を外せます。一方、LegalPositionを外すと合法手を選ぶこと自体が成立しません。こちらが必要な基盤（主木）の関係です。

09は全合法手と絞り込んだ候補の件数、および残した候補を表示します。10は各候補の確率と減点を表示します。11は探索で選んだ一手、深さ、節点数、点数、時間切れの有無を表示します。これらは一度結果を表示して終了する確認用の入口です。USIで繰り返し対局する入口は01・06・07・12です。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step09_PracticeOptions -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step10_LearnedEvaluation -c Release
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step11_Search -c Release
```

10の `ExampleData/sample-policy.json` は評価の変化を見るために手で書いた説明用の重みです。学習で得た重みではありません。10は第２引数に別のモデルJSONを渡せます。11も第２引数にモデルJSONを渡せば、その評価を探索に使用します。どちらも第１引数は局面指定です。

## 後の段階を見せない仕組み

ソリューションは１つです。固定名の `KifuwarabeShogiMaple.Reference` が共有ソースの実体を持ち、`Lessons000_Basic` 内には01〜12の解答例の実行入口を置きます。これら13プロジェクトに、自分で実装するstarter12プロジェクトを加えて、全体は25プロジェクトです。段階が増えても、共有ソースの所有者名は変えません。

各Stepは自分の `src/Program.cs` と `.csproj` を持ちます。`.csproj` の `Compile Include` がReferenceの必要な段階だけを指定し、`Link` がVisual Studio上の表示先をそのStepの `solutions/src/` 配下に指定します。これはWindowsの `.lnk` ファイルではなく、プロジェクト内のリンク表示です。共有ソースの編集先はどのStepから開いても同じ実体です。

```text
KifuwarabeShogiMaple.Reference/
  src/Engine/Policy/Step01_Resign/ResignPolicy.cs   実体
Lessons000_Basic/
  KifuwarabeShogiMaple.Step01_Resign/
    src/Program.cs                              このStepの入口
    Step01-Guide.md                             学習の入口・課題・実装順・判定
    solutions/Step01-Solution.md                 解答例への案内
    solutions/src/Engine/Policy/Step01_Resign/ResignPolicy.cs リンク表示
```

リンクの行はVisual Studio上の見え方であり、同じファイルをもう１つ保存するわけではありません。

- ResignにはFoundation自体を含めません。
- RandomMoveには履歴、評価、探索、学習、研究用コマンドを含めません。
- MaterialGainはRandomMoveへ駒の点数と候補の絞り込みだけを加えます。
- Referenceは共有ソース全体をビルドし、従来のUSIオプション・研究コマンドを引き続き扱います。
- Step12は現在の段階の共有ファイルを明示的に選び、自分の１行のProgramから共通の `ReferenceApplication` を呼びます。Reference側のProgramも同じ起動処理を使います。
- ReferenceとStep12は `KifuwarabeShogiMaple.Reference/Version.props` を共有し、配布物の名前は `KifuwarabeShogiMaple.exe` / `.dll` のままです。配布スクリプトはReferenceを使用します。

通常の局面再生はLegalPositionの `FromCommand(words)`、履歴を記録する再生はRepetitionHistoryで追加する `FromCommand(words, trackRepetitions)` に分けました。最初の合法手段階は後の履歴用フラグを知りません。実戦用Positionの既存メソッド群は `partial` で共有しており、すべてを継承に置き換えたわけではありません。

## 確認

課題はメソッド数だけで区切らず、まず初回に自作すべき部品かを判断します。Step04は完成済みのSFENパーサーに文字列を渡し、返されたBoardを表示する課題です。数字の解釈や成駒の読み取りは初回の実装対象に含めません。パーサーを自作する５段階は[任意の発展課題](../Advanced/SfenParser/Parser-Guide.md)へ分け、後のStepへ進む前提にはしません。自作を学ぶ場合は、小さな処理を完成させて次で利用する段階的実装を使います。

```powershell
dotnet build KifuwarabeShogiMaple.slnx -c Release -m:1
python Scripts/Test-GrowthStages.py
python Scripts/Test-Usi.py dotnet Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/bin/Release/net8.0/KifuwarabeShogiMaple.dll
python Scripts/Test-AvoidPolicy.py dotnet Lessons000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/bin/Release/net8.0/KifuwarabeShogiMaple.dll
```

段階追加時も、先行段階のプロジェクトが後のファイルなしでビルド・実行できることを保ちます。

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

各課題の冒頭に事前準備のコマンドを置いています。`Scripts/Deploy-Starter.py` は確認後、`--apply` で作業先へ反映します。全段階で同じ `--solution-directory` と `--project-name` を指定し、実装は１つの `src/`、段階別の問題文・ヒントと共通srcへのリンクは `studies/StepNN/` に集めます。自作コードを保持して部品を追加し、衝突時は止まります。[詳しい使い方](StarterExport.md)を参照してください。
作業先は `lesson-workspace.local.json` に保存し、`python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1` のように実行できます。段階番号だけを変えて、同じ設定で続けられます。
