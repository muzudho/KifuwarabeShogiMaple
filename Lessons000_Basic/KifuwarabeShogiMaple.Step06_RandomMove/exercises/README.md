# Step06：合法手からランダムに指す

## 事前準備：共通srcへこの段階を追加する

配布元リポジトリーのルートで実行します。作業先はリポジトリー直下の `lesson-workspace.local.json` に設定します。[設定例](../../../Configs/lesson-workspace.example.json)をコピーして編集できます。全段階で同じ設定を指定します。プロジェクトフォルダーはスクリプトが作ります。

```powershell
python Scripts/Export-Starter.py --step 6 --config lesson-workspace.local.json
```

これは確認だけです。表示を確認してから `--apply` を付けます。

```powershell
python Scripts/Export-Starter.py --step 6 --config lesson-workspace.local.json --apply
```

自作の `src/` を保持して、新しい部品と `studies/Step06/` を追加します。復習用プロジェクトは共通srcへのリンクです。管理下でない既存プロジェクトや異なる内容の同名ファイルには上書きしません。[安全なデプロイと以前の実装の引き継ぎ](../../../docs/StarterExport.md)を参照してください。

ソリューションフォルダーの `.slnx` を開き、プロジェクト内の `studies/Step06/README.md` から始めます。元のリポジトリーのstarterを直接編集する方法も使えます。

## この段階の目標

投了エンジンの一手を選ぶ方策を、合法手からのランダム選択に置き換えます。

## 使える土台

Step01とStep05を使う。履歴・探索・学習モデルは不要。

## 書き始める場所

[starterの案内](../starter/README.md)に、今回編集するファイルとメソッドをまとめています。クラスやフォルダーを最初から作る必要はありません。

## 自分で実装すること

1. 局面を受け取り、その局面の合法手から１手を選ぶ。合法手がなければ投了する。
2. Step01の通信を利用し、position と usinewgame で保持する局面を更新・初期化する。
3. 盤面の処理と一手を選ぶ処理を分け、後から選択方針を差し替えられるようにする。

## 完成の確かめ方

- usi、isready、position startpos、go、quit を送り、bestmove の値がStep05の一覧に含まれること。
- 合法手のない局面で resign を返し、usinewgame の後は開始局面の手を選ぶこと。
- ランダムなので毎回違う手になることは合格条件にしない。

お手本を動かす場合は、リポジトリーのルートで次を実行します。自分の実装と出力を比べてください。

```powershell
dotnet run --project Lessons000_Basic/KifuwarabeShogiMaple.Step06_RandomMove -c Release
```

入力例・出力の条件は確認用です。クラス名や処理の書き方まで一致させる必要はありません。まず動作を自分の言葉で説明してから作ってみてください。

## 困ったとき・作り終えたとき

まず [ヒント一覧](../hints/README.md) から、必要な道具の名前や考え方だけ確認できます。

[解答例を開く](../solutions/README.md)。先に自分の実装と違いを予想してから比べましょう。

## 自動で動作を確認する

デプロイ先の作業用ルートで、今回の段階をビルドして確認します。

```powershell
dotnet build studies/Step06/Step06.csproj -c Release
python studies/tools/Check-Exercise.py --step 6 --target studies/Step06/bin/Release/net8.0/KifuwarabeStudy.Step06.dll
```

別の構成で作ったプログラムには、配布元の `Scripts/Check-Exercise.py` に自分のDLLやexeを指定しても使えます。PASSは用意した動作例を通過した意味で、完全性や進捗率ではありません。クラス名や書き方は採点しません。
