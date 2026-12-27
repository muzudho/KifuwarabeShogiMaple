# 共通srcと段階別studiesへのデプロイ

`Scripts/Export-Starter.py` は、実装の実体を１つの `src/` に集め、段階ごとの問題文・ヒント・復習用プロジェクトを `studies/Step01/` などに用意します。Pythonの標準ライブラリーだけで動きます。

## 最初の準備

配布元リポジトリーのルートで実行します。コピー先は作業用プロジェクトのルートです。初回は新しいフォルダーか空のフォルダーを指定します。

```powershell
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice"
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice" --apply
```

最初のコマンドは確認だけで、フォルダーもファイルも作りません。表示内容を確認して `--apply` を付けると、再確認して書き込みます。

```text
KifuwarabePractice/
  KifuwarabePractice.slnx
  KifuwarabePractice.csproj
  src/                         ← 実装の実体はここだけ
  studies/
    README.md
    Step01/
      Step01.csproj            ← 必要な共通srcへのリンク
      Entry.cs                 ← この段階の入力・結果表示
      exercises/README.md
      hints/
    tools/                     ← 動作確認ツール
```

ソリューションを開くと、本体と復習用プロジェクト、各段階のREADMEを表示できます。リンクから編集したソースは共通srcにも反映されます。

## 次の段階も同じコピー先へ

```powershell
python Scripts/Export-Starter.py --step 2 --destination "D:/work/KifuwarabePractice"
python Scripts/Export-Starter.py --step 2 --destination "D:/work/KifuwarabePractice" --apply
```

`src/` の自作コードを保持して、新しい部品と `studies/Step02/` を追加します。段階ごとのフォルダーをコピー先に指定する必要はありません。通常は `--previous` も不要です。未実装のメソッドは自分で埋めてください。

本体をビルドすると、デプロイ済みの最も大きい段階番号の入口で起動します。小さい番号を再デプロイしても戻りません。

```powershell
dotnet build KifuwarabePractice.csproj -c Release
dotnet run --project KifuwarabePractice.csproj -c Release --no-build
```

復習と動作確認は、作業用ルートで段階を指定します。

```powershell
dotnet build studies/Step01/Step01.csproj -c Release
python studies/tools/Check-Exercise.py --step 1 --target studies/Step01/bin/Release/net8.0/KifuwarabeStudy.Step01.dll
```

各段階は、その時点で必要な共通srcだけを使います。過去のコードの保存ではなく、今のコードを小さな部品構成で動かす仕組みです。PASSは用意した動作例を通過した意味で、完全性の保証ではありません。

## 保持するファイルと管理ファイル

自作ソース、各段階のEntry.cs・プロジェクト・問題文・ヒントなどは、一度追加した後は保持します。同じ段階の再実行で初期スケルトンへ戻りません。

ツールが更新するのは、本体csproj・slnx、共通の `src/Program.cs`、`studies/Active.props`、`studies/README.md`、`studies/.starter-deployment.json` です。これらが手で変更されていた場合は上書きせず止まります。管理JSONは削除・編集しないでください。

未登録の同名ファイルに異なる内容がある場合や、登録済みファイルが消えている場合も中止します。リンク・ジャンクションを含むコピー先は使用できません。`bin`、`obj`、`.git`、完成済みReferenceのソースはコピーしません。

## 以前の作業場所から引き継ぐ場合

管理下でない既存プロジェクトへ自動で混ぜることはしません。以前の独立した作業フォルダーから移る場合は、新しいコピー先と `--previous` を指定します。

```powershell
python Scripts/Export-Starter.py --step 2 --destination "D:/work/KifuwarabePractice" --previous "D:/work/OldPractice"
python Scripts/Export-Starter.py --step 2 --destination "D:/work/KifuwarabePractice" --previous "D:/work/OldPractice" --apply
```

必要なsrcのうち、同じ相対パスのファイルを引き継ぎます。古いProgram.csは起動構成が異なるため取り込みません。複数の引き継ぎ元の内容が食い違う場合は止まります。引き継ぎ元は変更しません。

確認後の変更も再確認します。ただし、書き込み中のエラーや中断で追加途中のファイルが残ることはあります。自動削除はしないので、その場合は内容とエラーを確認してください。
