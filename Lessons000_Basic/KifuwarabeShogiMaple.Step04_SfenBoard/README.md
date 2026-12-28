# Step04：SFENの駒配置を表示する

[実装する順番](starter/implementation-order.md)：**Step04-01** から番号順に進めます。

このREADMEが、このレッスンの入口です。

局面を表す文字列のうち、盤上の駒配置を読みます。SFEN全体の手番・持ち駒・手数はまだ扱いません。

## 進め方

1. [事前準備と問題文を読む](exercises/README.md)。冒頭のコマンドでコピー先を確認し、必要なら作業用プロジェクトを書き出します。
2. [starterの案内を読む](starter/README.md)。今回編集するファイルとメソッドを確認して、自分で実装します。
3. 名前や考え方を忘れたら、[ヒント一覧](hints/README.md)から必要なものだけ読みます。
4. 実装をビルドし、[問題文の動作確認コマンド](exercises/README.md)で、自分のDLLを指定して確かめます。
5. 困ったときや完成した後に、[解答例](solutions/README.md)と見比べます。

全段階で同じソリューションフォルダーとプロジェクト名を指定します。自作srcを保持し、未登録の同名ファイルと衝突した場合は中止します。[安全な書き出しと前の実装の引き継ぎ](../../docs/StarterExport.md)も参照してください。

## フォルダーの役割

| 場所 | 内容 |
|---|---|
| [exercises](exercises/README.md) | 事前準備、問題文、完成の確かめ方 |
| [hints](hints/README.md) | 必要な順に読めるヒント一覧 |
| [starter](starter/README.md) | 自分で中身を書くためのひな形と、その使い方 |
| [solutions](solutions/README.md) | お手本のソースへの案内 |
| [src/Program.cs](src/Program.cs) | この直下のプロジェクトで解答例を動かす入口 |

この直下の `.csproj` と `src/Program.cs` は解答例の実行用です。自分の解答を書く場所は `starter`、または書き出した作業用フォルダーです。解答例のDLLを確認コマンドに渡すと、自分の実装の確認にはならないので、対象のパスを確認してください。

## レッスンの一覧と読む順番

[基礎レッスン一覧へ戻る](../README.md)

[前のレッスン](../KifuwarabeShogiMaple.Step03_InitialPosition/README.md)
[次のレッスン](../KifuwarabeShogiMaple.Step05_LegalMove/README.md)

前後のリンクは読む順番です。必要な先行段階は、このレッスンのstarterの案内で確認できます。
