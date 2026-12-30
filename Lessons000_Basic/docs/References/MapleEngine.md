# Mapleエンジンのデータとインターフェース

この資料は本エンジン固有のデータ形式・公開動作・互換条件をまとめたものです。課題番号や実装順には依存しません。USIそのものの定義は[USI通信資料](USI.md)、本エンジンのオプション名は[オプション一覧](MapleOptions.md)を参照してください。実装方法や完成コードは記載しません。

- [方策と通信のインターフェース](#interfaces)
- [盤の格納と表示](#board)
- [平手初期局面](#initial)
- [SFEN盤面の読込](#sfen)
- [駒・指し手・合法手・局面操作](#rules)
- [候補を選ぶ方策](#policy)
- [駒の価値と評価](#evaluation)
- [局面キーと履歴](#history)
- [練習用の候補選択](#practice)
- [モデル形式と候補の確率](#model)
- [探索と反則回避](#search)
- [実行と通信のライフサイクル](#runtime)

<a id="interfaces"></a>

## 方策と通信のインターフェース

方策は次の指し手を表す文字列を返す。通常手と特殊な応答の語彙はUSI通信資料のU2で定義する。通信クラスは方策の結果を受け取り、通信コマンドとして送る。方策は標準出力へ書き込まない。通信クラスも方策の結果自体を書き換えない。 通常のgoでは通信クラスがChooseMove()を呼び、その応答値をbestmoveコマンドへ載せて送る。通信クラス内で投了の応答値を直接決めない。go mateは別の要求として扱う。

コマンド処理は空でない語の配列を受け取り、続行可否をboolで返す。終了命令のみfalse、ほかは未知の語も含めtrue。入力ループは空行を除き、空白類で分割して空の語を除去する。入力終端または続行不可で終了し、コマンド処理後は標準出力をフラッシュする。応答の種類と順序はUSI通信資料U3を参照する。作者名はmuzudho、エンジン名はNameの値とする。

基礎通信クラスで扱わないコマンド名は、応答もエラー表示もせずに無視し、trueを返して次のコマンドを待つ。未知・未対応であることを理由に例外を投げたり、思考エンジンを終了したりしない。例えば未定義のコマンド名や、このプログラムでまだ扱わないpositionコマンドが該当する。これは本エンジンの基礎通信クラスの取り決めで、対応しているコマンドの引数が不正な場合とは区別する。

投了方策、ランダム方策、駒得方策は同じ指し手文字列の形式を使う。採用する方策や対応するコマンドの範囲は、実行するプログラムによって異なる。

<a id="board"></a>

## 盤の格納と表示

### Board.Board

- 引数なし。９×９の盤のコンストラクター。
- 81マスすべてが空マスを表す文字列「.」になる。
- 座標はfile・rankとも0～8。各マスの内容はstringとして保持する。

### Board.Index

- file・rankをintで受け取り、配列の添字をintで返す。
- 同じ段の９マスが連続する並びで、(0,0)は0、(8,8)は80になる。
- どちらかの座標が0～8でなければArgumentOutOfRangeException。

### Board.this[...].get

- file・rankを受け取るインデクサーの読み取り。戻り値はstring。
- 指定マスに保存されている文字列を返す。
- 盤を変更しない。範囲外の座標はIndexと同じ例外になる。

### Board.this[...].set

- file・rankと代入するstringを受け取るインデクサーの書き込み。
- 指定した１マスだけを渡された文字列へ変更する。
- 他のマスは変えない。範囲外の座標はIndexと同じ例外になる。

### BoardText.Print

- 正常なBoardを受け取り、標準出力へ表示する。戻り値なし。
- 列の見出しは9から1、行の見出しはaからi。rank=0から順に各９マスを表示する。
- 各マスは少なくとも幅２で右寄せし、その後に空白を置く。１段ごとに改行する。渡された盤を変更しない。

<a id="initial"></a>

## 平手初期局面

### InitialBoard.Create

- 引数なし。戻り値はBoard。
- 平手初期局面を返す。大文字が先手、小文字が後手、空マスは「.」。
- 上からlnsgkgsnl、.r.....b.、ppppppppp、空の３段、PPPPPPPPP、.B.....R.、LNSGKGSNLの配置。手番や持ち駒はここでは扱わない。

<a id="sfen"></a>

## SFEN盤面の読込

### SfenBoardExample.Show（初回レッスン）

- SFENの盤面部分のstringを受け取り、読み取った盤を標準出力へ表示する。戻り値なし。
- 完成済みのSfenBoard.ReadからBoardを受け取り、その盤をBoardText.Printへ渡す。
- 不正な入力のFormatExceptionは呼び出し元へ伝える。内部の解析処理は実装しない。

### SfenBoard.Read

- SFENの盤面部分だけをstringで受け取り、Boardを返す。
- /区切りで９段。1～9は連続する空マス数、PLNSGBRKと小文字版は駒、+は直後の駒の成りを表す。
- 各段はちょうど９マス。成れる文字はPLNSBRと小文字版。段数、幅、駒文字、末尾の+などが不正ならFormatException。手番・持ち駒や局面の合法性はまだ検証しない。

初回はこの入力と結果だけを使う。以下の内部メソッドは完成済みの部品であり、初回の課題ではない。自作する場合はAdvanced/SfenParserの発展課題に取り組む。

### SfenBoard.ReadUnpromotedPiece

- charを１文字受け取り、成っていない駒なら同じ文字のstringを返す。大小文字を保つ。
- 受け付ける文字はPLNSGBRKと小文字版。それ以外はFormatException。
- 数字と+の読み取りは、このメソッドへ渡す前に呼び出し側が担当する。

### SfenBoard.ReadPromotedPiece

- +の直後のcharを１文字受け取り、成れる駒なら+を先頭に付けたstringを返す。大小文字を保つ。
- 受け付ける文字はPLNSBRと小文字版。それ以外はFormatException。
- 末尾の+など、後続文字がない場合の検出は呼び出し側が担当する。

### SfenBoard.ReadEmptyCount（教材）

- charの数字1～9を受け取り、空マスの個数をintで返す。0やそれ以外の文字はFormatException。
- 盤を変更せず、標準出力にも書かない。

### SfenBoard.ReadRank（教材）

- 書き込み先の空のBoard、段番号rank（0～8）、１段の文字列rowを受け取る。戻り値なし。
- 指定された段の駒をboard[file, rank]へ書き込む。数字の空マスには書き込まず、その個数ぶん列を進める。
- １段はちょうど９マス。マス数の過不足はFormatException。駒の種類の判定は駒を読む部品へ任せる。

### SfenBoard.ReadTokens（教材の準備済み部品）

- １段のstringを受け取り、数字１文字か駒１枚のstringを順に返す。文字列を読む位置は内部で管理する。
- 例：「4+P4」は「4」「+P」「4」の３要素。末尾の+はFormatException。
- 駒の種類・段のマス数の検証と、盤への書き込みは担当しない。

### SfenBoard.ReadPieceToken（教材の準備済み部品）

- ReadTokensが返した数字以外のstringを１つ受け取る。ref引数は使わない。
- K・kはそのまま返す。それ以外はReadUnpromotedPiece、+なら後続文字をReadPromotedPieceへ渡す。
- 戻り値は盤の１マスへ入れるstring。例：「k」は「k」、「+P」は「+P」。盤への書き込みは行わない。
- 玉の枚数や配置の合法性を調べる部品ではない。

<a id="rules"></a>

## 駒・指し手・合法手・局面操作

### Pieces.Exists

- Pieceの読み取り用boolプロパティ。引数なし。
- KindがEmptyのときだけfalse、それ以外はtrue。
- Blackの値とは独立して駒の有無を判定し、状態を変更しない。

### Pieces.Square

- 0～80の正常な盤の添字を受け取り、USIのマス表記をstringで返す。
- 列は筋9～1、行は段a～i。添字0は9a、添字80は1iになる。
- マス表記の前後に空白や改行は付けない。

### Pieces.ToUsi

- 正常なMoveをUSI文字列に変換する。
- 通常手は移動元と移動先を連結し、成るなら末尾に+を付ける。例は7g7f、2b3c+。
- 駒打ちは大文字の駒文字、*、移動先の順。例はP*5e。出力ではなく戻り値として返す。

### Position.LegalMoves.Side

- 先手かどうかのboolを受け取り、intを返す。
- trueは0、falseは1。持ち駒配列の側の添字に使う。
- 局面や持ち駒を変更しない。

### Position.LegalMoves.ReadPiece

- 駒を表すcharを受け取り、PieceKindを返す。
- P,L,N,S,G,B,R,Kをそれぞれ歩、香、桂、銀、金、角、飛、玉へ対応させる。大小文字は同じ種類とする。
- 対応しない文字はEmpty。成りや先手・後手はこのメソッド単独では扱わない。

### Position.LegalMoves.Promoted

- PieceKindを受け取り、成った後のPieceKindを返す。
- 歩→と金、香→成香、桂→成桂、銀→成銀、角→馬、飛→龍。
- 対応にない種類はEmpty。入力のPieceや盤は変更しない。

### Position.LegalMoves.Unpromoted

- PieceKindを受け取り、元のPieceKindを返す。
- と金→歩、成香→香、成桂→桂、成銀→銀、馬→角、龍→飛。
- それ以外は入力の種類をそのまま返す。

### Position.LegalMoves.FarRank

- 正常なマスの添字を受け取り、0～8のintを返す。
- 手番側から見て相手陣の最奥段が0、自陣の最奥段が8。
- 成れる範囲は戻り値が0～2の段。先手と後手で向きが逆になる。

### Position.LegalMoves.DeadRank

- 駒の種類とFarRankでの段の距離を受け取り、boolを返す。
- 歩・香の距離0、桂の距離0または1でtrue。
- それ以外の組み合わせはfalse。成りの選択や王手の判定は行わない。

### Position.Position

- 盤のPiece配列、持ち駒のint二次元配列、先手番かのboolを受け取るコンストラクター。
- 渡された盤・持ち駒・手番をこの局面の状態として保持する。
- このコンストラクター単独では駒を動かさず、入力文字列も解析しない。

### Position.BlackToMove

- 引数なしの読み取り用boolプロパティ。
- 現在の手番が先手ならtrue、後手ならfalse。
- 状態を変更しない。

### Position.ReadBoard

- 正常なBoardを受け取り、81要素のPiece配列を返す。
- 「.」は空、大小文字は先手・後手、先頭の+は成駒。Boardの段順・列順を保つ。
- 入力のBoardを変更しない。

### Position.Start

- 引数なし。戻り値はPosition。
- 平手初期局面、双方の持ち駒なし、先手番の局面を返す。
- 呼び出しごとに新しい局面を作り、既存の局面を変更しない。

### Position.ReadSfen

- 盤面placement、手番turn、持ち駒inventoryをstringで受け取り、Positionを返す。
- turnはbまたはw。持ち駒なしは-、枚数１は駒文字だけ、２枚以上は数値と駒文字。大文字は先手、小文字は後手。
- 盤には双方の玉が１枚ずつ必要。手番、不正な持ち駒種類、同じ持ち駒種類の重複、1～18を外れる枚数や末尾の枚数だけはFormatException。盤面の書式も前段階の規則で検査する。

### Position.ReadCommandStart

- positionという語を除いた語の配列を受け取る。戻り値は局面と次に読む添字のタプル。
- startposなら次の添字は1。sfenなら盤面・手番・持ち駒・手数を受け取り、次の添字は5。
- SFENの手数は１以上の整数。保持するGamePlyは手数-1。それ以外の先頭語や不正な手数はFormatException。

### Position.TimeLimit.CheckSearchTime

- 引数・戻り値なし。設定済みの探索期限を確認する。
- 期限未設定なら何もしない。期限以上の時刻ならTimeoutException。
- 正常に期限内なら状態や局面を変更せず戻る。

### Position.LegalMoves.PathClear

- 正常な移動元・移動先と、その列差dx・行差dyを受け取り、boolを返す。
- 直線上で出発マスと到着マスの間に駒がなければtrue。
- 出発・到着マスの駒は途中の障害物として数えない。駒がその方向へ動けるかは別の判定。

### Position.LegalMoves.CanReach

- Pieceと正常な移動元・移動先を受け取り、boolを返す。
- 駒の種類、色による前後方向、途中の障害物を考慮して、移動先へ届くかを返す。同じマスへの移動はfalse。
- 玉は周囲１マス、馬は角の動きと玉の動き、龍は飛の動きと玉の動き。自玉の王手、二歩、駒打ちなどの最終的な合法性はここでは判定しない。

### Position.LegalMoves.PawnInFile

- 筋の配列上の位置0～8を受け取り、boolを返す。
- その筋に手番側の成っていない歩があればtrue。
- 相手の歩やと金だけならfalse。盤は変更しない。

### Position.LegalMoves.Apply

- 正常なMoveを受け取り、１手後の新しいPositionを返す。
- 移動・駒打ち・捕獲・成りを反映する。取った駒は成りを戻して持ち駒へ加える。手番を反転し、GamePlyを１増やす。
- 元の盤・持ち駒を変更しない。渡す手の合法性は呼び出し側で確認済みという前提。

### Position.LegalMoves.InCheck

- 調べる玉の側をboolで受け取り、boolを返す。
- 指定側の玉のマスへ相手の駒が届くならtrue。
- 盤を変更しない。双方の玉が存在する正常な局面を前提とする。

### Position.LegalMoves.LegalMoves

- allowDropsは駒打ちも列挙するかのbool。既定値はtrue。戻り値はMoveの列挙。
- 手番側の移動と許可された駒打ちを列挙する。自駒のあるマスへの移動、玉の捕獲、自玉に王手が残る手を除く。
- 成りの範囲、行き所のない駒、二歩、打ち歩詰めを守る。allowDrops=falseなら盤上の移動だけ。元の局面を変更しない。

### Position.AllLegalMoves

- 引数なし。戻り値はMoveの列挙。
- 駒打ちを含む、現在の手番の合法手を公開する。
- 元の局面を変更しない。

### Position.After

- 正常なMoveを受け取り、Positionを返す。
- Applyと同じ１手後の局面を公開する。
- 元の局面を変更しない。

### Position.ResearchInCheck

- 引数なしの読み取り用boolプロパティ。
- 現在の手番側の玉が王手されていればtrue。
- 状態を変更しない。

### Position.FindLegalMove

- USIの指し手文字列を受け取り、Moveを返す。
- 現在の合法手の中で、USI表記が一致する１手を返す。
- 合う合法手がなければFormatException。局面を進める処理は行わない。

### Position.FromCommand

- positionという語を除いた語の配列を受け取り、Positionを返す。
- startposまたはsfenの初期局面と、任意のmoves以降の指し手列を適用した現在局面を返す。
- 初期局面の後に語が続くなら最初はmoves。書式の不正や合法でない手はFormatException。入力配列は変更しない。

<a id="policy"></a>

## 候補を選ぶ方策

### RandomMovePolicy.RandomMovePolicy

- Positionを受け取るコンストラクター。
- 方策が選択に使う現在局面を保持する。
- 局面を進めたり、乱数で指し手を選んだりはしない。

### RandomMovePolicy.Candidates

- 引数なし。戻り値はMoveの列挙。
- 保持する現在局面の合法手を、駒打ちも含めて返す。
- 候補のランダム選択と標準出力は行わない。

### RandomMovePolicy.ChooseMove

- 引数なし。戻り値はUSI表記のstring。
- 候補があればランダムに１手を選ぶ。候補がなければ投了方策のresignを返す。
- 結果の前にbestmoveという語は付けず、標準出力には書かない。

### RandomMoveUsiProgram.ChooseMove

- 通信クラスの保持する現在局面を使う。戻り値はstring。
- ランダム方策が選んだ指し手のUSI表記、またはresignを返す。
- 局面はこのメソッドの呼び出しだけでは進めない。

### RandomMoveUsiProgram.HandleCommand

- 空ではないコマンドの語の配列を受け取り、続行可否のboolを返す。
- usinewgameで平手初期局面に戻す。positionで残りの語から現在局面を更新し、どちらもtrueを返す。
- positionがFormatExceptionになった場合は旧局面を保持し、info string と空白に続けて理由を出力して続行する。それ以外のコマンドは基礎通信クラスの振る舞いを引き継ぐ。

<a id="evaluation"></a>

## 駒の価値と評価

### Position.Material.Material

- 評価する側ownをboolで受け取り、intを返す。
- 盤上と持ち駒の価値について、自分の合計から相手の合計を引く。価値は宣言済みのPieceValues。
- 成駒の盤上の価値と、持ち駒になった元の駒の価値を区別する。局面は変更しない。

### Position.Material.ResearchEvaluation

- 引数なしの読み取り用intプロパティ。
- 現在の手番側から見たMaterialの評価値を返す。
- 先手固定の点数ではない。手番が逆の同じ配置では符号が逆になる。

### Position.Material.ResearchOrderScore

- 正常なMoveを受け取り、intを返す。
- 捕獲する駒の価値の２倍と、成ることによる価値の増分の和を返す。
- 探索候補の並べ替え用の点数。子局面を作った後の全体評価とは異なり、局面は変更しない。

### MaterialGainPolicy.MaterialGainPolicy

- Positionを受け取るコンストラクター。
- 継承元のランダム方策と同様に、候補選択で使う局面を保持する。
- 追加の状態変更や出力はない。

### MaterialGainPolicy.Candidates

- 引数なし。戻り値はMoveの列挙。
- 全合法手の１手後を元の手番側から見て評価し、最高点の候補をすべて返す。
- 同点を１手に絞らない。合法手０個なら空の候補。ランダム選択は継承元のChooseMoveの担当。

### MaterialGainUsiProgram.ChooseMove

- 通信クラスの現在局面を使い、stringを返す。
- 駒得方策で候補を絞った指し手のUSI表記、またはresignを返す。
- bestmoveの語や改行は付けず、標準出力には書かない。

<a id="history"></a>

## 局面キーと履歴

### Position.History.ResearchKey

- 引数なしの読み取り用stringプロパティ。
- 手番、盤の各駒の種類・色、持ち駒が同じなら同じキー。いずれかが違えば区別する。
- お手本との共通形式はb:またはw:に、先手を正・後手を負とした81個の駒種類番号をカンマ連結し、:と持ち駒配列の順序で16個の枚数をカンマ連結したもの。手数は含めない。

### Position.History.RepetitionHistory

- 引数なし。戻り値はRepetitionEntryの読み取り用一覧。
- 記録がなければ空の一覧、あれば初期局面から現在までを記録順に返す。
- 呼び出し側がこの戻り値を通して元の一覧を変更できないようにする。

### Position.History.IsBeforeFourfold

- 過去のキー別出現回数、次のキー、任意の途中の２つのキーを受け取り、boolを返す。
- 過去の回数に同じ途中キーの出現を加え、次にそのキーを追加しても４回目にならなければtrue。
- 辞書にないキーの過去回数は0。辞書とキーを変更しない。

### Position.History.FromCommand

- 語の配列とtrackRepetitionsを受け取り、Positionを返す。
- falseでは履歴なし版と同じ局面。trueでは初期局面を含め、各手後のキー・指した側・王手の有無を記録する。
- 初期局面のMoverBlackはnull、Checkはfalse。入力の書式・指し手の不正は前段階と同じFormatException。

<a id="practice"></a>

## 練習用の候補選択

### BeginnerStrategies.Enabled

- BeginnerMoveOptionsの読み取り用boolプロパティ。
- KeepCornerLances・AdvanceCentralPawns・AvoidImmediateCapture・PreferPromotionsのどれかがtrue、またはPreferCapturesがOff以外ならtrue。
- PreferProtectedPawnExchangeだけでは有効化しない。設定値は変更しない。

### BeginnerStrategies.All

- 引数なし。戻り値はBeginnerMoveOptions。
- 端の香車維持・中央の歩・即取り回避・成り優先を有効にし、駒取りはAvoidLosingExchangeにする。
- PreferProtectedPawnExchangeは既定のfalseのまま。

### BeginnerStrategies.ExchangePieceRank

- PieceKindを受け取り、交換比較用のintを返す。
- 歩1、と金2、香3、桂4、成香5、成桂6、銀7、成銀8、金9、角10、飛11、馬12、龍13、玉14。それ以外は0。
- Materialの点数とは別の順位で、状態を変更しない。

### BeginnerStrategies.Prefer

- Move配列と各候補の採用条件を受け取り、Move配列を返す。
- 条件を満たす候補が１つ以上あれば、それらを元の順序で返す。
- 条件に合う候補が０個なら元の候補を返す。空入力は空のまま。

### BeginnerStrategies.IsQuietCornerLanceMove

- 正常なMoveを受け取り、boolを返す。
- 手番側の初期位置の端の香車が、相手駒を取らずに盤上を移動する手ならtrue。
- 駒打ちは対象外。ほかの手はfalse。

### BeginnerStrategies.CentralPawnsAdvanced

- 引数なし。戻り値はint。
- 手番側の初期の歩の列の中央７筋で、初期位置に自分の歩が残っていない筋の数を返す。
- 端の２筋は数えない。盤は変更しない。

### BeginnerStrategies.IsInitialCentralPawnPush

- 正常なMoveを受け取り、boolを返す。
- 手番側の初期の歩の列の中央７筋から、空マスへ歩を進める盤上の手ならtrue。
- 駒打ち・駒取り・端の２筋は対象外。

### BeginnerStrategies.CanCaptureImmediately

- マスtargetを受け取り、boolを返す。
- targetの相手駒を、手番側が次の１手で合法に取れるならtrue。
- 空マス・自駒・玉はfalse。強制成りの条件と、自玉が王手になる取り方の除外を含む。

### BeginnerStrategies.KnightHasUsefulUnpromotedAttack

- 桂馬の正常なMoveを受け取り、boolを返す。
- 不成で進めた桂の利きが、相手駒または相手玉の周囲１マスへ届くならtrue。
- 元の局面を変更しない。不成りの利きを残す必要性を判定する。

### BeginnerStrategies.FilterPromotionChoices

- 合法手のMove配列を受け取り、候補の配列を返す。
- 同じ移動先への成り・不成りが両方ある場合、歩・角・飛は成り、香は奥から２段目なら成りを優先する。
- 桂は不成りの有用な利きを残せるかで選ぶ。ほかの種類や片方しか合法でない手、駒打ちはそのまま残す。

### BeginnerStrategies.IsLosingCapture

- 正常なMoveを受け取り、boolを返す。
- 低い交換順位の相手駒を高い順位の自駒で取り、その直後にその駒を相手が合法に取り返せるならtrue。
- 駒取りでなければfalse。順位は移動前の成りを含む駒の種類で比べる。

### BeginnerStrategies.AllowsImmediateMajorCapture

- 正常なMoveを受け取り、boolを返す。
- その手の後、相手が自分の飛・角・龍・馬のどれかを次の１手で合法に取れるならtrue。
- 元の局面を変更しない。取られる歩だけを調べる判定ではない。

### BeginnerStrategies.IsProtectedPawnExchange

- 正常なMoveを受け取り、boolを返す。
- 歩を空マスへ不成で突き、そこへ相手の歩が取りに来るすべての手に対して、安全に取り返せる場合にtrue。
- 相手の取りが０個、歩以外の取り、成る取り、または安全な取り返しがない応手が１つでもあればfalse。駒打ちは対象外。

### BeginnerStrategies.IsImmediateMate

- 合法なMoveを受け取り、boolを返す。
- １手進めた後に相手玉が王手され、相手の合法手が１つもなければtrue。
- 王手でない合法手０個の局面は、ここでは詰みとしない。元の局面を変更しない。

### BeginnerStrategies.BeginnerCandidates

- 合法手配列とBeginnerMoveOptionsを受け取り、候補配列を返す。
- 設定が無効または入力が空ならそのまま返す。有効な方策に応じ、成り・損な交換・即取り・駒取り・歩交換・香・中央の歩の優先を順に適用する。
- 候補をすべてなくさない。王手中は香・中央の歩などの静かな優先を適用しない。序盤の中央の歩はGamePly<8かつ進んだ筋が２未満の場合に限る。

### BeginnerStrategies.PracticeCandidates

- 合法手配列、方策設定、即詰みを先に確認するboolを受け取り、候補配列を返す。
- 即詰み確認が有効で詰む候補があれば、それらだけを返す。
- それ以外はBeginnerCandidatesと同じ結果。元の局面を変更しない。

<a id="model"></a>

## モデル形式と候補の確率

### Position.LearnedEvaluation.PolicyFeatures

- 正常なMoveを受け取り、特徴名のstring配列を返す。
- piece、to、from、capture、promote、drop、checkの７種類。後手のマスは先手から見た同じ向きへ反転する。
- キー形式はpiece:種類、to:種類:マス、from:種類:マス、capture:取る駒の種類、promote:True/False、drop:True/False、check:True/False。駒打ちの移動元は-1。元の局面は変更しない。

### AvoidPolicy.Load

- モデルJSONファイルのパスを受け取り、AvoidPolicyを返す。
- Versionが1、Weightsが存在し、すべての重みが有限の数値であるモデルを読み込む。
- 空モデルや条件違反はFormatException。JSONの書式エラーとファイル入出力の例外は呼び出し側へ伝わる。

### AvoidPolicy.Probabilities

- Positionと重複のない候補一覧を受け取り、候補→doubleの辞書を返す。
- 各候補の特徴に対応する重みの合計からsoftmax確率を求める。未知の特徴の重みは0。
- 候補０個なら空辞書。大きな点数でも指数計算があふれにくい形で計算し、確率の合計を1にする。局面・モデル・候補は変更しない。

### AvoidPolicy.Penalties

- Positionと重複のない候補一覧を受け取り、候補→intの辞書を返す。
- 最大確率との比率の自然対数を20倍して減点とし、下限-100で丸めて整数化する。最も高い確率の候補は0。
- 確率の下限には1e-300を使う。整数への丸めはMath.Roundの既定動作。候補０個なら空辞書。

<a id="search"></a>

## 探索と反則回避

### Position.Search.PerpetualCheckLossMoves

- 引数なし。戻り値は除外候補のMove集合。
- 履歴がなければ空。自分が王手を継続した区間で３回現れた局面へ、自分の王手または相手の応手後に戻る候補を除外対象とする。
- 履歴・元の局面を変更しない。期限内に検査できなければTimeoutExceptionが呼び出し元へ伝わる。

### Position.Search.RootMoves

- 連続王手の反則を避けるかのboolを受け取り、Moveの列挙を返す。
- falseなら全合法手。trueなら反則につながる候補を除いた代替手があればそれらを返す。
- 除外候補がない場合や代替手がなくなる場合は全合法手を残す。

### Position.Search.ReviewBishopExchange

- 基準のMoveと根の候補一覧を受け取り、採用するMoveと点数の組、またはnullを返す。
- 相手の角道に歩を差し出す基準手に対し、角交換と取り返しが成立する別の歩の候補を同じ深さで比較する。基準より良いものだけを返す。
- 対象外の基準手、比較候補なし、改善なしはnull。比較は各根の１手後から３手分。探索中は期限を守り、元の局面は変更しない。

### Position.Search.BestMove

- millisecondsは0～1000、残りの引数は各方策・詰み・千日手の設定。戻り値はMove?。
- 合法手がなければnull。あれば合法手を返す。Materialの評価と有効な方策を使い、１手読み・全応手の比較・有効な追加確認の完了した結果を採用する。
- 範囲外のmillisecondsはArgumentOutOfRangeException。時間切れでも未検証の手や不必要な投了に替えない。LastScore・LastNodes・LastDepth・LastTimedOutを更新する。詰みの点数は通常の駒得より優先し、千日手をまたいで詰みを証明しない。

<a id="runtime"></a>

## 実行と通信のライフサイクル

### UsiProtocol.Run

- 標準入力でUSIコマンドを受信し、標準出力で応答する。戻り値なし。
- usi→エンジン名・作者・option定義・usiok、isready→readyok。positionで局面、setoptionで設定を更新する。通常goはinfoとbestmoveを高々１回公開し、合法手なしはbestmove resign。
- go mateはcheckmate notimplemented。go infinite/ponderでは結果を保留し、stop/ponderhitで１回公開する。quit・入力終端で終了。空行と未知のコマンドは読み飛ばす。具体的なoption名と既定値は共通資料のMapleOptions.mdを必ず参照する。

### ReferenceApplication.Run

- 起動引数string[]を受け取り、戻り値なし。
- 数値の表記をInvariantCultureへそろえる。開発用コマンドが引数を処理したら戻り、通常時はUSIの実行へ進む。
- この入口自体はUSI以外の説明を標準出力へ追加しない。

