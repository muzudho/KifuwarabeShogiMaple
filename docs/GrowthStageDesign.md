# 成長段階設計（Growth-Stage Design）

このリポジトリーで採用した設計手法の呼称です。アピール文書でもこの名称を使います。

読者には今の段階で必要なコードだけを見せます。設計者は先の段階を試作してから境界を決めますが、前の段階へ未来用の設定フラグや研究コードを持ち込みません。各段階は、その後のソースをコンパイル対象に含めずに実行できます。

## 全体の通し番号

段階番号はFoundation・Policy・Protocolで共通です。同じ番号は必ず同じ成長段階を指します。例えばPolicyとProtocolの `Step01_Resign` は、どちらも「投了する」の段階です。責務が分かれているため置き場所は２つですが、別の段階ではありません。

| 番号 | 成長段階 | 置き場所 | 試すプロジェクト |
|---|---|---|---|
| 01 | 投了する | Policy・Protocol / `Step01_Resign` | `KifuwarabeShogiMaple.Resign` |
| 02 | 空の盤を持つ | Foundation / `Step02_EmptyBoard` | `KifuwarabeShogiMaple.EmptyBoard` |
| 03 | 平手初期配置を置く | Foundation / `Step03_InitialPosition` | `KifuwarabeShogiMaple.InitialPosition` |
| 04 | SFENの駒配置を読む | Foundation / `Step04_SfenBoard` | `KifuwarabeShogiMaple.SfenBoard` |
| 05 | 合法手を生成する | Foundation / `Step05_LegalPosition` | 次の06で利用 |
| 06 | ランダムに指す | Policy・Protocol / `Step06_RandomMove` | `KifuwarabeShogiMaple.RandomMove` |
| 07 | 駒得で候補を絞る | Policy・Protocol / `Step07_MaterialGain` | `KifuwarabeShogiMaple.MaterialGain` |
| 08 | 局面履歴を記録する | Foundation / `Step08_RepetitionHistory` | 実戦用プロジェクト |
| 09 | 初歩的な選択の工夫を加える | Policy / `Step09_PracticeOptions` | 実戦用プロジェクト |
| 10 | 学習済みモデルで評価する | Policy / `Step10_LearnedEvaluation` | 実戦用プロジェクト |
| 11 | 応手や詰みを調べる | Policy / `Step11_Search` | 実戦用プロジェクト |
| 12 | 実戦用のUSI機能を揃える | Protocol / `Step12_CurrentEngine` | `KifuwarabeShogiMaple` |

これは読む順番です。後の番号がすべての先行段階へ依存するという意味ではありません。必要な土台と上乗せする方策の依存関係は、下の表で別に示します。実行用プロジェクト名は変更せず、既存の起動コマンドを保ちます。

## 最初に実行するもの

すべてリポジトリーのルートで実行します。

```powershell
dotnet run --project KifuwarabeShogiMaple.Resign -c Release
```

このプロジェクトの `src/Program.cs` は `new ResignUsiProgram().Run();` の１行です。最初に読む共有ソースは次の２つだけです。

- `KifuwarabeShogiMaple/src/Protocol/Step01_Resign/ResignUsiProgram.cs`
- `KifuwarabeShogiMaple/src/Engine/Policy/Step01_Resign/ResignPolicy.cs`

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
dotnet run --project KifuwarabeShogiMaple.EmptyBoard -c Release
dotnet run --project KifuwarabeShogiMaple.InitialPosition -c Release
dotnet run --project KifuwarabeShogiMaple.SfenBoard -c Release -- "4k4/9/9/9/4+P4/9/9/9/4K4"
```

盤を文字で表示する処理は `Development/Examples/BoardText.cs` に置き、USIの標準出力には混ぜません。これらは昔のエンジンのコピーではなく、実戦用Positionの初期配置とSFEN読込にも使う共通の積み木です。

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
dotnet run --project KifuwarabeShogiMaple.RandomMove -c Release
dotnet run --project KifuwarabeShogiMaple.MaterialGain -c Release
```

`RandomMovePolicy : ResignPolicy` は「一手を選ぶ」を上書きします。合法手がないときは土台の投了へ戻ります。`MaterialGainPolicy : RandomMovePolicy` は「候補の一覧」だけを上書きし、同点候補からのランダム選択は下の段階へ任せます。これが上乗せする方策（副木）です。

MaterialGainを使わずRandomMoveを起動すれば、盤面やUSI受付を書き直さずに駒得の判断を外せます。一方、LegalPositionを外すと合法手を選ぶこと自体が成立しません。こちらが必要な基盤（主木）の関係です。

## 後の段階を見せない仕組み

ソリューションは１つです。６つの段階用プロジェクトは、短い `src/Program.cs` と `.csproj` を持ちます。`.csproj` の `Compile Include` が共通ソースの必要な段階だけを指定します。共通ソースをプロジェクトごとにコピーしません。

- ResignにはFoundation自体を含めません。
- RandomMoveには履歴、評価、探索、学習、研究用コマンドを含めません。
- MaterialGainはRandomMoveへ駒の点数と候補の絞り込みだけを加えます。
- 既存の `KifuwarabeShogiMaple` プロジェクトは全段階を含み、従来のUSIオプション・研究コマンドを引き続き扱います。

通常の局面再生はLegalPositionの `FromCommand(words)`、履歴を記録する再生はRepetitionHistoryで追加する `FromCommand(words, trackRepetitions)` に分けました。最初の合法手段階は後の履歴用フラグを知りません。実戦用Positionの既存メソッド群は `partial` で共有しており、すべてを継承に置き換えたわけではありません。

## 確認

```powershell
dotnet build KifuwarabeShogiMaple.slnx -c Release -m:1
python Scripts/Test-GrowthStages.py
python Scripts/Test-Usi.py dotnet KifuwarabeShogiMaple/bin/Release/net8.0/KifuwarabeShogiMaple.dll
python Scripts/Test-AvoidPolicy.py dotnet KifuwarabeShogiMaple/bin/Release/net8.0/KifuwarabeShogiMaple.dll
```

段階追加時も、先行段階のプロジェクトが後のファイルなしでビルド・実行できることを保ちます。
