# Step04：SFENの駒配置を表示する

## 事前準備：共通srcへこの段階を追加する

配布元リポジトリーのルートで実行します。作業先はリポジトリー直下の `lesson-workspace.local.json` に設定します。[設定例](../../../Configs/lesson-workspace.example.json)をコピーして編集できます。全段階で同じ設定を指定します。プロジェクトフォルダーはスクリプトが作ります。

```powershell
python Scripts/Export-Starter.py --step 4 --config lesson-workspace.local.json
```

これは確認だけです。表示を確認してから `--apply` を付けます。

```powershell
python Scripts/Export-Starter.py --step 4 --config lesson-workspace.local.json --apply
```

自作の `src/` を保持して、新しい部品と `studies/Step04/` を追加します。復習用プロジェクトは共通srcへのリンクです。管理下でない既存プロジェクトや異なる内容の同名ファイルには上書きしません。[安全なデプロイと以前の実装の引き継ぎ](../../../docs/StarterExport.md)を参照してください。

ソリューションフォルダーの `.slnx` を開き、プロジェクト内の `studies/Step04/README.md` から始めます。元のリポジトリーのstarterを直接編集する方法も使えます。

## この段階の目標

局面を表す文字列のうち、盤上の駒配置を読みます。SFEN全体の手番・持ち駒・手数はまだ扱いません。

## 使える土台

Step02の盤を利用する。Step03の初期配置生成への依存は不要。

## 書き始める場所

[starterの案内](../starter/README.md)に、今回編集するファイルとメソッドをまとめています。クラスやフォルダーを最初から作る必要はありません。

## 自分で実装すること

1. スラッシュで９段に区切り、数字は連続する空きマスとして読む。各段は展開後９マスになる。
2. 大文字と小文字で先後を区別し、+P のような成り駒も１マスに置く。
3. 知らない記号、段数やマス数の不一致、不正な成りをエラーとして扱う。
4. 玉のない空の盤も配置の表示として許す。引数で指定された配置を表示する。

## 完成の確かめ方

- 9/9/9/9/9/9/9/9/9 を渡すと空の盤になること。
- 4k4/9/9/9/4+P4/9/9/9/4K4 を渡すと中央に成り歩、上下に玉が出ること。
- 9/9 や 8/9/9/9/9/9/9/9/9 はエラーになること。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step04_SfenBoard -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

## 困ったとき・作り終えたとき

まず [ヒント一覧](../hints/README.md) から、必要な道具の名前や考え方だけ確認できます。

[解答例を開く](../solutions/README.md)。先に自分の実装と違いを予想してから比べましょう。

## 自動で動作を確認する

デプロイ先の作業用ルートで、今回の段階をビルドして確認します。

```powershell
dotnet build studies/Step04/Step04.csproj -c Release
python studies/tools/Check-Exercise.py --step 4 --target studies/Step04/bin/Release/net8.0/KifuwarabeStudy.Step04.dll
```

別の構成で作ったプログラムには、配布元の `Scripts/Check-Exercise.py` に自分のDLLやexeを指定しても使えます。PASSは用意した動作例を通過した意味で、完全性や進捗率ではありません。クラス名や書き方は採点しません。
