# Step12：USIのオプション定義（必読）

このレッスンのusi応答で通知する定義です。名前の大小文字・型・既定値・範囲を表記どおりに扱います。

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

通常の探索時間の上限は200ms。movetime指定時は通信の余裕を差し引き、残り時間・秒読み・加算時間の指定時も余裕を確保します。infinite/ponderの結果はstop/ponderhitまで公開を保留します。
