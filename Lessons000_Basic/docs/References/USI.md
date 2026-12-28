# USI通信資料

出典：[将棋所「USIプロトコルとは」](https://shogidokoro2.stars.ne.jp/usi.html)。以下は参照用の索引と基本表です。詳しい構文・条件・通信例は原資料の同名の節を読んでください。

<a id="u1"></a>

## U1 通信の基本

標準入力でGUIから受信し、標準出力でGUIへ送信します。コマンドと引数は半角空白で区切り、送信行は改行で終えます。通信以外の文章を混ぜません。

原資料：冒頭の「USIプロトコル全般における注意」。

<a id="u2"></a>

## U2 指し手・特殊な応答・終局通知

| 意味 | 方向 | 通信表記 |
| --- | --- | --- |
| 通常の移動 | エンジン→GUI | `bestmove 7g7f` |
| 成る移動 | エンジン→GUI | `bestmove 8h2b+` |
| 持ち駒を打つ | エンジン→GUI | `bestmove G*5b` |
| 投了 | エンジン→GUI | `bestmove resign` |
| 入玉勝ち宣言 | エンジン→GUI | `bestmove win` |
| エンジンの勝ちで終局 | GUI→エンジン | `gameover win` |
| エンジンの負けで終局 | GUI→エンジン | `gameover lose` |
| 引き分けで終局 | GUI→エンジン | `gameover draw` |

`bestmove` の後ろは指し手・特殊な応答の値です。`gameover` の後ろは対局結果です。同じ勝ちという意味でも通信方向と役割が違います。この出典には `bestmove draw` の定義はありません。

原資料：「bestmove」「エンジンの投了について」「入玉勝ち宣言について」「gameover」。

<a id="u3"></a>

## U3 コマンドと応答

| GUIからの命令 | エンジンの応答・役割 |
| --- | --- |
| `usi` | `id name`、`id author`、必要な `option`、最後に `usiok` |
| `isready` | 準備完了後に `readyok` |
| `setoption` | オプションの設定 |
| `usinewgame` | 対局開始の通知 |
| `position` | 思考する局面の指定 |
| `go` | 思考開始、終了時に `bestmove` |
| `go ponder` / `go infinite` | 応答を返すタイミングにも条件がある。原資料参照 |
| `stop` / `ponderhit` | 思考の停止・通常思考への切替 |
| `go mate` | `checkmate`。未対応なら `checkmate notimplemented` |
| `gameover` | 対局結果の通知 |
| `quit` | プログラム終了 |

原資料：「GUIからエンジンに送られるコマンド」「エンジンからGUIに送られるコマンド」「対局における通信の具体例」。

<a id="u4"></a>

## U4 局面と指し手の表記

筋は1～9、段はa～i。移動元と移動先を並べ、成りは末尾に `+`。駒打ちは大文字の駒種、`*`、打つマスの順です。SFENは盤面・手番・持ち駒・手数を表します。全駒種と盤面の区切り方は原資料「SFENによる盤面と指し手の表記について」を参照してください。
