// TODO[Step09-14]-[01]: ■ 仕様：IsImmediateMateの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: IsImmediateMate
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 合法なMoveを受け取り、boolを返す。
// ・ １手進めた後に相手玉が王手され、相手の合法手が１つもなければtrue。
// ・ 王手でない合法手０個の局面は、ここでは詰みとしない。元の局面を変更しない。
