# 当然予算法：探索予算とアルゴリズムを分けて比較する

利用者命名、2026-12-05。予算を増やすだけでは改善としない。A（基準・200ノード）、A′（同じ基準・300ノード）、B（変更・300ノード）を比較し、BがAにもA′にも強くなったことを実測する。ノートPCでの実時間も併記する。

## 今回の比較対象

これは実戦８系の直接比較ではなく、同じPosition合法手生成器を使う隔離研究エンジン。AとA′は駒収支評価・反復深化・全幅negamax、Bは同じ評価に捕獲/成りによる手順序とalpha-beta枝刈りを加える。前回完了反復の最善手を先に読む。AvoidPolicyの重みは使わず、評価関数を固定して探索側の変更を調べる。実戦系の先行詰み研究を上書きしない。

最初のB（v1）は一手読み全体が完了しない局面で最初の合法手へ戻る。300ノードより候補が多い局面では評価済みの良い手まで捨てていた。B v2は完了反復が一つもない場合に限り、一手評価済み候補の最善を退避手に使う。`PartialRoot=true`、`Depth=0`として全根完了と区別する。深い反復の途中結果は浅い完了反復と比較しない。

## 測り方

- ノードはNegamaxに入った回数。根、葉、反復深化での再訪も含め、上限を超えて訪問しない。
- 合法手生成の内部安全確認、退避手生成、手の属性による並べ替えの検査数は探索ノード外。そのコストを含む実時間を別途記録。並べ替えでは子局面の評価を呼ばない。
- 全版で最大深さ５、ノード比較中は１秒の保護期限。期限到達した局は判定保留。
- 同時間比較は両方10ms、ノード上限を実質解除し最大深さ９。期限はノード入口で協調確認するため、合法手生成等による超過はあり、実測時間も確認する。ハードリアルタイム保証ではない。
- 開始局面ごとにBを先手/後手で交代。詰みだけを勝敗に数え、64手打ち切りと四回同局面は判定保留。連続王手の千日手を引き分けに偽装しない。入玉宣言は未実装。
- 全着手を同じ合法手生成器で再検証。独立実装による照合ではない。親局面の全棋譜を各要求で合法再生する時間は探索時間外だが、全版で同じ。
- 同一開始局面の先後両方が完了した組の成績も確認する。片側だけの完了成績、少数の終盤局面だけから採用しない。

## 再現コマンド

```powershell
dotnet build Step000_Basic/KifuwarabeShogiMaple.Step12_CurrentEngine/KifuwarabeShogiMaple.Step12_CurrentEngine.csproj -c Release -o artifacts/budget-research
python Scripts/Compare-Budgets.py artifacts/budget-research/KifuwarabeShogiMaple.dll
python Scripts/Compare-Budgets.py artifacts/budget-research/KifuwarabeShogiMaple.dll --positions artifacts/budget-research/positions.json --output artifacts/budget-research/comparison.json --max-plies 64
python Scripts/Compare-Budgets.py artifacts/budget-research/KifuwarabeShogiMaple.dll --positions artifacts/budget-research/holdout-positions.json --output artifacts/budget-research/holdout-time.json --max-plies 64 --equal-time-ms 10
```

入力は `{"positions":[{"id":"局面識別子","position":"startpos moves 7g7f 3c3d"}]}`。`sfen ... moves ...`も使用可能。出力に入力とDLLのSHA256、全着手、完了深さ、探索ノード、順序検査数、実時間、停止理由を保存する。各局終了で保存する。

## 初回検証

Release警告０・エラー０。0/1/30/200/300ノード上限、合法退避、完全探索の深さ２で全幅と枝刈りの評価一致、一手詰の終端確認、途中一手評価を完了深さと混同しないこと、同ノード検索の再現性を検査。既存USI・AvoidPolicy・合法性10件・0/1/200msも通過。

開発用はhaifrz-6の40手局とkomadokun_depth10の60手局、それぞれ終局24手前/12手前の４開始局面。B v1は対A200も対A′300も２勝１敗５保留。同時間比較は１勝１敗６保留。B v2は対A200が４勝１敗３保留、対A′300が２勝１敗５保留。開発用の数値であり採用根拠ではない。

v2固定後、開発用と全着手列が異なる完了対局を新しい順で２局選び、同じ抽出規則で４局面を保留評価にした。選定規則と元棋譜SHAはholdout-positions.jsonに固定。ただし相手は同じ２エンジンで、対局間・局面間の相関がある。結果と採否は後段に追記する。

## 保留評価の結果と採否

`artifacts/budget-research/holdout-v2.json`：対A200は０勝２敗６保留、対A′300も０勝２敗６保留。`holdout-time-v2.json`：10ms同士は１勝０敗７保留。全着手同一生成器で合法確認。10ms比較の実測平均はA10.131ms/B10.129ms、最大A10.504ms/B10.907ms。時間方式は非決定的で、一回の成績を安定した差とは解釈しない。

ノード比較の敗局は双方ともhaifrz-6戦由来の局面で、対A′のBは一手の完了評価へ退避する場面が多く、終盤はDepth0/PartialRootとなる手もあった。元の開始局面が不利なことと、変更版が強いことを分けるため、先後対の未完了を含めたまま勝率を水増ししない。開発用で良く見えた変更が、別局面での強化を示さなかった。

**今回は採用条件を満たさない。実戦系へ未統合・未配布、接続・次局要求の変更なし。** 次の課題は、予算内で相手の強制応手を扱う配分と、評価関数を軽く改善して浅い読みでも危険を下げる方法。今回の保留群を見て再調整したら、別の保留群で再評価する。

## 次の採用条件

現段階の少数試験では実戦版へ採用しない。Bを再修正したら今回の保留評価も開発用に移し、別の対局・序中盤を含む新しい評価群で確認する。先後対の未完了を減らし、A/A′への勝ち越しが複数の独立した開始局面で再現し、同時間で悪化しないことを確認。実戦版への統合時は実戦８系自体との比較、既存詰み反例・合法性・時計・停止を再検査する。Floodgate目標はこのノートPCでR2000、ランキングはトップのratingリンクから辿る。
