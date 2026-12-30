# 共通srcと段階別studiesへのデプロイ

`Scripts/Deploy-Starter.py` は、実装の実体を１つの `src/` に集め、段階ごとの問題文・ヒント・復習用プロジェクトを `studies/Step01/` などに用意します。Pythonの標準ライブラリーだけで動きます。

## 最初の準備

毎回同じ作業先を使う場合は、設定ファイルを指定できます。このPC用にはリポジトリー直下の `lesson-workspace.local.json` を用意しています。ローカル設定はGitの対象外です。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --apply
```

次は `--step 2` に変えるだけです。新しく設定を作る場合は [設定例](../Configs/lesson-workspace.example.json) を `lesson-workspace.local.json` にコピーして編集します。

```json
{
  "version": 1,
  "solution_directory": "D:/github.com/muzudho/KifuwarabeWCSC37",
  "project_name": "KifuwarabeWCSC37"
}
```

設定内の相対パスは、設定ファイルのあるフォルダーが基準です。コマンドの実行場所には左右されません。上の例のように絶対パスも使えます。段階番号と `--apply` は設定に保存せず、毎回コマンドで指定します。任意の `previous` は引き継ぎ元パス文字列の配列です。

同じ項目をコマンドラインにも指定すると、コマンドラインを優先します。`--previous` を指定した場合は設定内の一覧全体を置き換えます。`--config` と従来の `--destination` は併用できません。未知のキーや不正な型、重複したキーはエラーにします。

設定を使っても既存プロジェクトへの合流可否や衝突の確認は変わりません。作成済みの未管理プロジェクトを指定すると中止するので、表示内容を確認してください。

## 設定ファイルを使わず指定する場合

配布元リポジトリーのルートで実行します。`--solution-directory` はソリューションフォルダー、`--project-name` はプロジェクト名です。直下にその名前のプロジェクトフォルダーを作成します。全段階で同じ２つの指定を使います。

```powershell
python Scripts/Deploy-Starter.py --step 1 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine"
python Scripts/Deploy-Starter.py --step 1 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine" --apply
```

最初のコマンドは確認だけで、フォルダーもファイルも作りません。表示内容を確認して `--apply` を付けると、再確認して書き込みます。

```text
MyShogiSolution/
  MyEngine.slnx
  MyEngine/
    MyEngine.csproj
    src/                       ← 実装の実体はここだけ
    studies/
      Study-Guide.md
      Step01/
        Step01.csproj          ← 必要な共通srcへのリンク
        Entry.cs               ← この段階の入力・結果表示
        Step01-Guide.md
        hints/
      tools/                   ← 動作確認ツール
```

ソリューションを開くと、本体と復習用プロジェクトを表示できます。各段階のGuideは、そのStepプロジェクト内から開きます。ソリューション項目には全体案内のStudy-Guide.mdだけを登録し、同じGuideを二重表示しません。リンクから編集したソースは共通srcにも反映されます。

## 次の段階も同じ指定で

```powershell
python Scripts/Deploy-Starter.py --step 2 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine"
python Scripts/Deploy-Starter.py --step 2 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine" --apply
```

`src/` の自作コードを保持して、新しい部品と `studies/Step02/` を追加します。段階ごとのフォルダーをコピー先に指定する必要はありません。通常は `--previous` も不要です。未実装のメソッドは自分で埋めてください。

本体をビルドすると、デプロイ済みの最も大きい段階番号の入口で起動します。小さい番号を再デプロイしても戻りません。

以下のビルド・実行・動作確認は、生成されたプロジェクトフォルダー（例：`D:/work/MyShogiSolution/MyEngine`）で実行します。

```powershell
dotnet build MyEngine.csproj -c Release
dotnet run --project MyEngine.csproj -c Release --no-build
```

復習では段階を指定します。

```powershell
dotnet build studies/Step01/Step01.csproj -c Release
python studies/tools/Check-Exercise.py --step 1 --target studies/Step01/bin/Release/net8.0/KifuwarabeStudy.Step01.dll
```

各段階は、その時点で必要な共通srcだけを使います。過去のコードの保存ではなく、今のコードを小さな部品構成で動かす仕組みです。PASSは用意した動作例を通過した意味で、完全性の保証ではありません。

## 実装の始め方

実装順の番号は `01`～`99`、`HH100`～`HH999`、`HHH1000`～と続けます。Hと数字の間に区切り文字は入れません。[番号の規則](LessonNumbering.md)を参照してください。

各段階の `StepNN-Guide.md` を上から読み、準備→タスク一覧→課題と実装順→判定の順に進めます。実装するメソッドの `TODO` に同じ番号が付いています。例えばStep01は、`ResignPolicy.ChooseMove` → `HandleCommand` の順です。取り次ぎと入力ループは準備済みです。１つ書くたびにビルドし、段階全体を書き終えたら動作確認します。途中の未実装メソッドで止まることはあります。

コメントは `TODO[Step01-01]-[00]` が本体、`TODO[Step01-01]-[01]` が必読の仕様、`[02]` 以降がその項目の任意のヒントです。Visual Studioのタスク一覧を「説明」の昇順で並べると、実装→仕様→ヒント→次の実装の順に進めます。本体のTODOだけを実装ファイルに置き、ヒントは `hints/tasks/` のコメントだけのC#ファイルへ分けます。ヒントのTODO行は困り事の見出しだけです。ダブルクリックするとヒント専用ファイルが開き、本文は `#region ヒント本文` の中で読めます。開いた時点で折りたたまれていることまでは保証しません。既存のレッスン全体のMarkdownヒントも引き続き利用できます。

デプロイでは、ヒント専用C#を `studies/StepNN/hints/tasks/` へ置き、復習用プロジェクトと本体のCompile項目に登録します。C#のタスク一覧に認識させるための登録で、ヒントファイルには宣言や実行コードを置きません。デプロイ時にもコメントとregionだけであることを確認します。

本体は **■ 実装：**、出典一覧は **■ 仕様参照：**、ヒントは **・ ヒント：** が目印です。

## 同じ段階の教材を新版へ更新する

配布元リポジトリーで、更新したい段階だけ指定します。

```powershell
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --refresh
python Scripts/Deploy-Starter.py --config lesson-workspace.local.json --step 1 --refresh --apply
```

Step01の問題文・ヒント・実装手順・起動用ファイルと、必要なスケルトンや確認ツールを確認します。配布時の内容から変更されていないファイルだけを、新しい配布内容に差し替えます。自作コードや書き込んだメモは保持します。更新も従来のStepフォルダー内で行うため、旧版のStepフォルダーが増えることはありません。

Step02以降の教材を追加・削除する操作ではありません。必要な共通srcには前段階の部品が含まれる場合があります。共有部品も、編集してあれば保持します。別の段階のstudiesフォルダー、ビルド出力、自作ファイルを削除しません。自作コードを消して最初からやり直す操作とも異なります。

初回デプロイ時に記録したハッシュで判別するため、一度配布内容を編集してあれば、`--refresh` でも自動で上書きしません。保持されたファイルは一覧に表示されます。内容を見比べながら取り込んでください。

## 保持するファイルと管理ファイル

自作ソース、各段階のEntry.cs・プロジェクト・問題文・ヒントなどは、一度追加した後は保持します。同じ段階の再実行で初期スケルトンへ戻りません。

ツールが更新するのは、本体csproj、共通の `src/Program.cs`、`studies/Active.props`、`studies/Study-Guide.md`、`studies/.starter-deployment.json` です。これらが手で変更されていた場合は上書きせず止まります。ソリューションは現在の内容を読み、既存のプロジェクト・設定・ソリューション項目・コメントを保持して登録を追加します。確認後に変更されていれば中止します。管理JSONは削除・編集しないでください。

未登録の同名ファイルに異なる内容がある場合や、登録済みファイルが消えている場合も中止します。リンク・ジャンクションを含むコピー先は使用できません。`bin`、`obj`、`.git`、完成済みReferenceのソースはコピーしません。

## 以前の作業場所から引き継ぐ場合

管理下でない既存プロジェクトへ自動で混ぜることはしません。以前の独立した作業フォルダーから移る場合は、新しいコピー先と `--previous` を指定します。

```powershell
python Scripts/Deploy-Starter.py --step 2 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine" --previous "D:/work/OldPractice"
python Scripts/Deploy-Starter.py --step 2 --solution-directory "D:/work/MyShogiSolution" --project-name "MyEngine" --previous "D:/work/OldPractice" --apply
```

必要なsrcのうち、同じ相対パスのファイルを引き継ぎます。古いProgram.csは起動構成が異なるため取り込みません。複数の引き継ぎ元の内容が食い違う場合は止まります。引き継ぎ元は変更しません。

確認後の変更も再確認します。ただし、書き込み中のエラーや中断で追加途中のファイルが残ることはあります。自動削除はしないので、その場合は内容とエラーを確認してください。

## ソリューションと互換性

ソリューションフォルダーに `.slnx` が１つあれば、それに登録します。指定したプロジェクト名と同名の `.slnx` があればそれを優先し、存在しなければ新規作成します。複数あって特定できない場合や、旧 `.sln` しかない場合は中止します。既存の未管理プロジェクトへの自動合流には対応していません。

プロジェクト名は英字か `_` で始め、英数字・`_`・`-`・`.` を使えます。パス、Windows予約名、末尾の `.` は使えません。

以前の `--destination` は互換用に残しています。その場合は従来どおりプロジェクトルートを直接指定し、名前は `KifuwarabePractice` 固定です。新しい２つの引数とは併用できません。既存の従来方式の作業先は、そのまま `--destination` で続けてください。

## 仕様を読んでから実装する

各項目の `[01]` は出典一覧です。読む資料の名前と節を確認し、共通資料で必要な定義を調べてから `[00]` を実装します。課題の答えや、そのメソッドが返す具体的な値を出典一覧へ抜き出しません。書き方に困った人だけが `[02]` 以降のヒントを開きます。

共通資料の実体は `Lessons000_Basic/docs/References/` に１つだけあります。USIの規約、本エンジンのインターフェース、オプション定義をまとめ、複数の課題から参照します。課題番号を付けない資料なので、他の応答や関連する機能も併せて読めます。

デプロイ後も共通資料の実体は `studies/docs/References/` に１つです。復習用プロジェクトにはNone項目のリンクを登録し、ソリューションエクスプローラーの docs/References からMarkdownを開けます。タスク一覧用の出典一覧C#は `studies/docs/StepNN/` に置き、コメントのみか検査します。`--refresh` は未編集の資料と案内を更新し、学習者が編集したコードやメモを保持します。

## 同じ設定ファイルでビルドと判定をする

配布元リポジトリーのルートで、デプロイと同じ設定を使います。

```powershell
python Scripts/Check-Exercise.py --config lesson-workspace.local.json --step 1
```

設定のsolution_directoryとproject_nameから復習用のStepプロジェクトを探し、Releaseでビルドしてから動作確認します。出力先はMSBuildのTargetPathを取得するため、DLLのパスや対象フレームワーク名を手入力しません。ビルドに失敗した場合は中止し、古いDLLを判定しません。Debugなら `--configuration Debug` を追加します。

相対パスは設定ファイルの場所を基準にします。設定項目や設定ファイルを増やす必要はありません。従来の `--target` 指定は、ビルド済みのexe・dllを直接判定する場合に引き続き使えます。`--config` と `--target` は同時に指定できません。

## 内容と段階が分かる文書名

全体の入口はREADME.mdを残し、各Stepは固有の名前にしています。

| 文書 | Step02の例 |
| --- | --- |
| 紹介・準備・タスク一覧・課題・実装順・判定 | Step02-Guide.md |
| ヒント一覧 | hints/Step02-Hints.md |
| 項目別ヒント一覧 | hints/tasks/Step02-HintIndex.md |
| 仕様参照先一覧 | docs/Step02/Step02-Specifications.md |

既存のデプロイ先では、管理情報に記録された旧名を新名へ移し、文書内のリンクとソリューション項目も更新します。編集したメモは保持し、変更先に別のファイルがあれば上書きせず中止します。プレビュー後に文書が変わった場合も中止します。通常のデプロイ・更新コマンドで移行でき、手で名前を付け直す必要はありません。

旧版の問題文と実装順はGuideへ統合し、管理対象の旧ファイルを削除します。旧文書に追記がある場合は、Guide末尾の「引き継いだ記録」に内容を残します。exercisesフォルダーは空になった場合だけ削除し、未登録の自作ファイルがあれば残します。指定していないStepと自作srcは削除しません。
