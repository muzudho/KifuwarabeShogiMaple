# Mapleエンジンのオプション一覧

<a id="options"></a>

## エンジンオプション一覧

本エンジン固有の名前・型・既定値・範囲です。USI一般のコマンド定義は[USI通信資料](USI.md)を参照してください。

```text
option name AvoidPolicyFile type string default <empty>
option name random-move type check default false
option name KeepCornerLances type check default false
option name AdvanceCentralPawns type check default false
option name AvoidImmediateCapture type check default false
option name PreferProtectedPawnExchange type check default false
option name PreferCaptures type spin default 0 min 0 max 2
option name PreferPromotions type check default false
option name ImmediateMateFirstPass type check default false
option name AvoidImmediateMateOnTimeout type check default false
option name AvoidPerpetualCheckLoss type check default false
option name ScoreQuietFourfoldRepetition type check default false
option name ScoreNonPerpetualFourfoldRepetition type check default false
option name ReviewBishopExchange type check default false
option name CheckForcedMateInThree type check default false
option name CheckTwoReplyMateInThree type check default false
option name CheckThreeReplyMateInThree type check default false
option name CheckFourReplyMateInThree type check default false
option name CheckMateInThreeWithHistory type check default false
```
