# 基礎レッスン

[実装し終わったら：Step01の合否確認へ](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md#実装後の判定)

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。実装手順に表示されている課題の順に進めてください。

課題は将棋のルール・データ・評価・指し手選択とUSIの対局処理に絞っています。段階切替の取り次ぎや共通の起動・表示・入出力は準備済みです。既存番号は維持し、実装する必要がなくなった番号はタスク一覧から外しています。

小さなプログラムから始めて、将棋の思考エンジンを段階的に作るレッスンです。まずは **[Step01：USIで接続して投了する](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md)** を開いてください。

作業先は `lesson-workspace.local.json` に保存し、`python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1` のように実行できます。段階番号だけを変えて、同じ設定で続けられます。

## 初めてレッスンを始めるとき

1. [Step01の案内](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md)から、事前準備と問題文へ進みます。
2. 事前準備のコマンドを実行して、コピー元とコピー先を確認します。ソリューションフォルダーとプロジェクト名を選び、次の段階も同じ２つの指定を使います。
3. 問題がなければ同じコマンドへ `--apply` を追加し、作業用のstarterを書き出します。
4. ソリューションフォルダーの `.slnx` を開き、プロジェクト内の `studies/StepNN/StepNN-Guide.md` から「実装する順番」へ進みます。`Step01-01` のような番号と同じ番号のTODOを探し、順番に実装します。使うクラスやメソッドの名前を忘れたら、その課題のヒントを必要な分だけ読めます。
5. 自分の実装をビルドし、問題文の確認コマンドへ自分のDLLを指定します。完成した後や詰まったときに、解答例と比較してください。

必要なものは、C#をビルドできる.NET SDKと、事前準備・動作確認のスクリプトを動かすPythonです。コマンドはリポジトリーのルート（この `Lessons000_Basic` の１つ上）で実行します。実際のコマンドと作業するファイルは、各レッスンの案内から確認できます。

Step01を終えたら、各案内の「次のレッスン」か、下の一覧から進めます。既に途中まで進めている場合は、その段階の「ここから始める」を選んでください。

## タスク一覧から実装箇所へ移動する

1. Visual Studioの **［表示］→［タスク一覧］** を開きます。標準のショートカットは **Ctrl+\ を押してから T** です。
2. 表示対象を選ぶ欄があれば **［コメント］** を選び、**［説明］列を昇順**に並べます。
3. タスク一覧の検索欄に **`Step01-`** と入力して、Step01のTODOに絞ります。
4. `[00]` が実装、`[01]` が必読資料への案内、`[02]` 以降が任意のヒントです。項目を選んだら、コードを書く前に必ず仕様を読んでください。

本体は **■ 実装：**、出典一覧は **■ 仕様参照：**、任意のヒントは **・ ヒント：** が目印です。

タスク一覧から開くC#ファイルは出典一覧です。実際の仕様は docs/References の共通資料で読みます。[Step01の仕様一覧](KifuwarabeShogiMaple.Step01_Resign/docs/Step01-Specifications.md)からも読めます。

ヒント行には困り事の見出しだけを表示し、本文は実装ファイルとは別の、コメントだけのC#ファイルに置いています。タスク一覧のヒントをダブルクリックすると、そのヒント専用ファイルへ移動します。本文は `#region ヒント本文` にまとめてあり、折りたたまれている場合は必要なときに展開します。開いたときの折りたたみ状態はVisual Studioの設定や保存状態に依存します。[項目別ヒント一覧](KifuwarabeShogiMaple.Step01_Resign/hints/tasks/Step01-HintIndex.md)からも開けます。

「現在のプロジェクト」だけでは、リンクされた前段階のTODOも含まれるため、段階番号で絞ります。検索欄が見当たらない場合も、説明列を番号順に並べて `Step01-` のまとまりから進められます。

番号は `01`～`99`、`HH100`～`HH999`、`HHH1000`～`HHH9999` と続けます。３桁以上では数字の桁数より１個少ないHを付け、Hと数字の間は区切りません。既存の番号を振り直さず、文字コード順でもこの順番になります。これは本教材での約束です。VS2026の説明列が使う比較方式は実画面では未確認です。 [番号の規則](../docs/LessonNumbering.md)も参照してください。

TODOコメントを残しておけば、行が増えても移動できます。完了した項目を一覧から外したい場合は、同じ項目番号の本体・仕様・ヒントのコメントの先頭の `TODO` を `完了` などへ変更します。

**タスク一覧に表示されないときは、ソースを保存し、取り組んでいるレッスンのプロジェクトを一度ビルドしてください。** ビルド後に少し待ってから、タスク一覧を確認します。それでも見つからない場合は、検索欄の段階番号や表示範囲、［コメント］の選択を確認してください。

[タスク一覧の公式説明](https://learn.microsoft.com/en-us/visualstudio/ide/using-the-task-list)（検索欄とその表示位置は、このPCのVS2026では未確認です）。拡張機能や移動スクリプトは不要です。

他の段階では、検索する番号を `Step02-`、`Step03-` のように変えます。

## このフォルダーの役割

このフォルダーは学習用です。思考エンジン本体のビルド・実行には不要で、`KifuwarabeShogiMaple.Reference` 単体でビルド・実行できます。

まず各レッスンのプロジェクト直下のREADMEを開き、事前準備から進めます。自分の作業用プロジェクトで実装します。道具の名前などを忘れたらヒントを必要な分だけ読み、自分で作った後や詰まったときに解答例と比較してください。

別の場所で作業したい場合は、各課題の冒頭にある事前準備のコマンドを使えます。[安全な書き出しと前の実装の引き継ぎ](../docs/StarterExport.md)も参照してください。

お手本へのリンクを編集するとReferenceの実体が変わります。自分の解答を試す場所と区別してください。

## レッスン一覧

| 段階 | 案内 | 課題 | ヒント | starter | 解答例 |
|---|---|---|---|---|---|
| 01 | [ここから始める](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md) | [USIで接続して投了する](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step01_Resign/hints/Step01-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step01_Resign/Step01-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step01_Resign/solutions/Step01-Solution.md) |
| 02 | [ここから始める](KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md) | [空の盤を表示する](KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step02_EmptyBoard/hints/Step02-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step02_EmptyBoard/Step02-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step02_EmptyBoard/solutions/Step02-Solution.md) |
| 03 | [ここから始める](KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md) | [平手の初期配置を表示する](KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step03_InitialPosition/hints/Step03-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step03_InitialPosition/Step03-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step03_InitialPosition/solutions/Step03-Solution.md) |
| 04 | [ここから始める](KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md) | [SFENの駒配置を表示する](KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step04_SfenBoard/hints/Step04-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step04_SfenBoard/Step04-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step04_SfenBoard/solutions/Step04-Solution.md) |
| 05 | [ここから始める](KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md) | [合法手を一覧にする](KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step05_LegalMove/hints/Step05-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step05_LegalMove/Step05-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step05_LegalMove/solutions/Step05-Solution.md) |
| 06 | [ここから始める](KifuwarabeShogiMaple.Step06_RandomMove/Step06-Guide.md) | [合法手からランダムに指す](KifuwarabeShogiMaple.Step06_RandomMove/Step06-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step06_RandomMove/hints/Step06-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step06_RandomMove/Step06-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step06_RandomMove/solutions/Step06-Solution.md) |
| 07 | [ここから始める](KifuwarabeShogiMaple.Step07_MaterialGain/Step07-Guide.md) | [駒得で候補を絞る](KifuwarabeShogiMaple.Step07_MaterialGain/Step07-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step07_MaterialGain/hints/Step07-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step07_MaterialGain/Step07-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step07_MaterialGain/solutions/Step07-Solution.md) |
| 08 | [ここから始める](KifuwarabeShogiMaple.Step08_RepetitionHistory/Step08-Guide.md) | [同じ局面の出現回数を数える](KifuwarabeShogiMaple.Step08_RepetitionHistory/Step08-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step08_RepetitionHistory/hints/Step08-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step08_RepetitionHistory/Step08-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step08_RepetitionHistory/solutions/Step08-Solution.md) |
| 09 | [ここから始める](KifuwarabeShogiMaple.Step09_PracticeOptions/Step09-Guide.md) | [初歩的な方針で候補を絞る](KifuwarabeShogiMaple.Step09_PracticeOptions/Step09-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step09_PracticeOptions/hints/Step09-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step09_PracticeOptions/Step09-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step09_PracticeOptions/solutions/Step09-Solution.md) |
| 10 | [ここから始める](KifuwarabeShogiMaple.Step10_LearnedEvaluation/Step10-Guide.md) | [モデルで候補を評価する](KifuwarabeShogiMaple.Step10_LearnedEvaluation/Step10-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step10_LearnedEvaluation/hints/Step10-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step10_LearnedEvaluation/Step10-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step10_LearnedEvaluation/solutions/Step10-Solution.md) |
| 11 | [ここから始める](KifuwarabeShogiMaple.Step11_Search/Step11-Guide.md) | [先を読んで一手を選ぶ](KifuwarabeShogiMaple.Step11_Search/Step11-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step11_Search/hints/Step11-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step11_Search/Step11-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step11_Search/solutions/Step11-Solution.md) |
| 12 | [ここから始める](KifuwarabeShogiMaple.Step12_CurrentEngine/Step12-Guide.md) | [実戦用USIエンジンとして動かす](KifuwarabeShogiMaple.Step12_CurrentEngine/Step12-Guide.md#実装すること) | [ヒント](KifuwarabeShogiMaple.Step12_CurrentEngine/hints/Step12-Hints.md) | [書き始める](KifuwarabeShogiMaple.Step12_CurrentEngine/Step12-Guide.md#タスク一覧を開いて始める) | [解答例](KifuwarabeShogiMaple.Step12_CurrentEngine/solutions/Step12-Solution.md) |

`starter` は自分で実装するプロジェクトです。ソリューションでは `Lessons000_Basic/Starters` にまとめています。前の段階のstarterのソースへリンクして積み上げます。既存の各Stepプロジェクトは、引き続き解答例を動かす入口です。

[課題にする範囲と準備済みの基準](../docs/EngineExercises.md)
