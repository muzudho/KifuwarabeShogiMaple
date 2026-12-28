// TODO[Step11-01]-[01]: ■ 仕様：PerpetualCheckLossMovesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step11_Search/Position.Search.cs
// メンバー: PerpetualCheckLossMoves
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 引数なし。戻り値は除外候補のMove集合。
// ・ 履歴がなければ空。自分が王手を継続した区間で３回現れた局面へ、自分の王手または相手の応手後に戻る候補を除外対象とする。
// ・ 履歴・元の局面を変更しない。期限内に検査できなければTimeoutExceptionが呼び出し元へ伝わる。
