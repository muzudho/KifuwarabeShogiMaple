# Step01：USIで接続して投了する

## 事前準備：作業用starterを安全にコピーする

リポジトリーのルートで、まずコピーできるかを確認します。コピー先は例なので、まだ存在しない新しいフォルダー名に置き換えてください。

```powershell
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice/Step01"
```

このコマンドは確認だけで、ファイルやフォルダーを作りません。表示されたコピー元・コピー先を確認してから、同じ指定に `--apply` を付けます。

```powershell
python Scripts/Export-Starter.py --step 1 --destination "D:/work/KifuwarabePractice/Step01" --apply
```

コピー先が既にある場合は、空のフォルダーでも中止します。既存のプロジェクトやファイルを上書きしません。必要な前段階の部品も集めるので、書き出したプロジェクトはそのフォルダーだけでビルドできます。

前の課題を別の場所で実装した場合は、その場所を `--previous "前の作業フォルダー"` で指定できます。必要なら複数回指定します。コピー元に未実装部分があれば、書き出した後も実装が必要です。[書き出し方法と引き継ぎの詳しい説明](../../../docs/StarterExport.md)を参照してください。

コピー先の `.csproj` を開いてから、以下の課題へ進みます。元のリポジトリー内で作業する場合は、各段階のstarterを直接編集する方法も引き続き使えます。

## この段階の目標

盤面をまだ持たない、投了だけする思考エンジンを作ります。

## 書き始める場所

[starterの案内](../starter/README.md)に、今回編集するファイルとメソッドをまとめています。クラスやフォルダーを最初から作る必要はありません。

## 自分で実装すること

1. 標準入力を１行ずつ読み、空行を読み飛ばして、終了指示まで次の入力を待つ。
2. usi にはエンジン名・作者名・usiok の３行、isready には readyok を返す。
3. 通常の go には bestmove resign を１回返す。go mate には checkmate notimplemented を返す。
4. quit または入力の終端で終了する。position や usi と関係のない入力で落ちない。盤面、探索、後の段階のオプションは持ち込まない。

## 完成の確かめ方

- usi、isready、position startpos、go、quit をそれぞれ別の行で送る。usiok、readyok、bestmove resign が順に現れ、終了すること。
- 空行をはさんだ入力、go mate、入力の終端でも試す。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step01_Resign -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

## 困ったとき・作り終えたとき

まず [ヒント一覧](../hints/README.md) から、必要な道具の名前や考え方だけ確認できます。

[解答例を開く](../solutions/README.md)。先に自分の実装と違いを予想してから比べましょう。

## 自動で動作を確認する

自分のプログラムをビルドしてから、リポジトリーのルートで実行します。下のパスは例なので、自分の実行ファイルへ置き換えてください。

```powershell
python Scripts/Check-Exercise.py --step 1 --target "D:/work/MyEngine/bin/Release/net8.0/MyEngine.dll"
```

.exeも指定できます。確認対象として表示されたパスが自分のプログラムか確認してください。PASSは用意した動作例を通過した意味で、未確認のケースも含めた完全性や進捗率ではありません。クラス名やソースの書き方は採点しません。確認例はお手本の段階別テストと共用しています。
