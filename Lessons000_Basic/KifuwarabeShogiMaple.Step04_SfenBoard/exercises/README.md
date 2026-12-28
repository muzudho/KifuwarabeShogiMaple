# Step04：SFENの駒配置を表示する

改善のため、番号は飛び番になることがあります。抜けた番号を探して実装する必要はありません。実装手順に表示されている課題の順に進めてください。

[実装する順番](../starter/implementation-order.md)：**Step04-01** から番号順に進めます。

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

## 再挑戦：教材を新しい版に更新する

同じ段階にもう一度取り組むとき、配布元の教材が更新されていれば、配布元リポジトリーのルートで次を実行します。まず更新内容を確認します。

```powershell
python Scripts/Export-Starter.py --config lesson-workspace.local.json --step 4 --refresh
```

表示を確認してから、`--apply` を付けて反映します。

```powershell
python Scripts/Export-Starter.py --config lesson-workspace.local.json --step 4 --refresh --apply
```

配布時から編集していない問題文・ヒント・スケルトンなどを、同じStepフォルダー内で新版に差し替えます。自分で書いたコードやメモは保持します。古いStepフォルダーを丸ごと削除する必要はありません。

**この操作は、自作コードを初期化して最初からやり直す操作ではありません。** 編集済みのファイルは保持されるため、新版と見比べながら取り組んでください。更新後は「実装する順番」の最初の番号から進めます。[更新と保持の詳しい説明](../../../docs/StarterExport.md)も参照してください。

## この段階の目標

局面を表す文字列のうち、盤上の駒配置を読みます。SFEN全体の手番・持ち駒・手数はまだ扱いません。

## 使える土台

Step02の盤を利用する。Step03の初期配置生成への依存は不要。

## 書き始める場所

[starterの案内](../starter/README.md)に、今回編集するファイルとメソッドをまとめています。クラスやフォルダーを最初から作る必要はありません。

## 課題の範囲

将棋のデータ・ルール・指し手選択とUSIの対局処理を実装します。段階を差し替えるための取り次ぎ、アクセサー、起動・表示・ファイル読込などの共通用具は準備済みです。具体的に書くメソッドは[実装する順番](../starter/implementation-order.md)のチェック項目を確認してください。「準備済み」の項目は実装不要です。

## 自分で実装すること

1. スラッシュで９段に区切り、数字は連続する空きマスとして読む。各段は展開後９マスになる。
2. 大文字と小文字で先後を区別し、+P のような成り駒も１マスに置く。
3. 知らない記号、段数やマス数の不一致、不正な成りをエラーとして扱う。
4. 玉のない空の盤も配置として許す。引数の受付と表示は準備済みの入口を使って確認する。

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

## 実装前に必ず読む仕様

[この段階の仕様一覧](../docs/README.md)を開いて、取り組む項目の参照先を確認してください。タスク一覧では `[00]` が実装、`[01]` が出典一覧です。ソリューションエクスプローラーの docs/References で共通資料を開き、指定された節を必ず読んでから実装します。書き方に困ったときだけ `[02]` 以降のヒントを開きます。
