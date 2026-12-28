// TODO[Step09-13]-[01]: ■ 仕様：IsProtectedPawnExchangeの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: IsProtectedPawnExchange
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 正常なMoveを受け取り、boolを返す。
// ・ 歩を空マスへ不成で突き、そこへ相手の歩が取りに来るすべての手に対して、安全に取り返せる場合にtrue。
// ・ 相手の取りが０個、歩以外の取り、成る取り、または安全な取り返しがない応手が１つでもあればfalse。駒打ちは対象外。
