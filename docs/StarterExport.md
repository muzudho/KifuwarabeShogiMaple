# starterを自分の作業場所へ書き出す

`Scripts/Export-Starter.py` は、１段階のstarterと、その段階に必要な前の段階のソースを集めて、独立した作業用プロジェクトを作ります。Pythonの標準ライブラリーだけで動きます。

## まず確認だけ行う

リポジトリーのルートで実行します。コピー先は例です。まだ存在しない新しいフォルダー名に置き換えてください。

```powershell
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice/Step01"
```

コピーするファイル、コピー元、コピー先を表示します。この段階では、コピー先の親を含め、ファイルやフォルダーを作りません。必要なソースが足りない場合や、コピー先が既にある場合は中止します。

## 再確認してコピーする

```powershell
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice/Step01" --apply
```

`--apply` を付けても確認を省略しません。コピー先のフォルダーを新規作成し、各ファイルも排他的に新規作成します。既存ファイルを上書きするオプションはありません。空のコピー先フォルダーも拒否するので、事前に作成しないでください。

コピー先の `.csproj` を開き、`src/` のTODOを実装します。前段階のファイルも実体としてコピーするため、元のstarterを参照する相対リンクは残りません。モデルの例など必要な `ExampleData` も含めます。`bin`、`obj`、`.git`、完成済みのReferenceのソースは集めません。

元のstarterに前段階の自作コードを書いていれば、その現在の内容をコピーします。未実装のままなら、コピー後も未実装です。

## 別の場所で書いた前段階の実装を引き継ぐ

例えばStep02を別の場所で完成させた後、Step03を作る場合です。

```powershell
python Scripts/Export-Starter.py --step 3 --destination "D:/work/KifuwarabePractice/Step03" --previous "D:/work/KifuwarabePractice/Step02"
python Scripts/Export-Starter.py --step 3 --destination "D:/work/KifuwarabePractice/Step03" --previous "D:/work/KifuwarabePractice/Step02" --apply
```

`--previous` のフォルダーの `src/` を調べ、今回必要な前段階の同名ファイルを優先してコピーします。前の作業場所自体は変更しません。今回の `Program.cs` や新しい課題のファイルは、今回のstarterから用意します。

部品が複数の作業場所に分かれていれば、`--previous` を複数回指定できます。同じ部品の内容が指定元どうしで異なる場合は、勝手に選ばずコピー前に中止します。見つからない部品は元のstarterから集めるので、表示されるコピー元と引き継ぎ件数を確認してください。

## ビルドと確認

```powershell
dotnet build "D:/work/KifuwarabePractice/Step01/KifuwarabeShogiMaple.Step01_Resign.Starter.csproj" -c Release
python Scripts/Check-Exercise.py --step 1 --target "D:/work/KifuwarabePractice/Step01/bin/Release/net8.0/KifuwarabeShogiMaple.Step01_Resign.Starter.dll"
```

既にある `KifuwarabeWCSC37` などのプロジェクトへ自動で混ぜる機能ではありません。新しいフォルダーで作業するか、必要な中身を自分で既存プロジェクトへ移します。

確認で書き込み権限や空き容量などを完全に保証できるわけではありません。コピー中のエラーや中断では、作成途中のフォルダーが残る場合があります。その場合も既存ファイルの上書きや、残った内容の自動削除はしません。内容を確認してから、新しいコピー先でやり直してください。
