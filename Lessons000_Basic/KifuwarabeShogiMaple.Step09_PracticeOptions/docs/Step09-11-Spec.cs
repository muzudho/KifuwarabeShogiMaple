// TODO[Step09-11]-[01]: ■ 仕様：IsLosingCaptureの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: IsLosingCapture
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 正常なMoveを受け取り、boolを返す。
// ・ 低い交換順位の相手駒を高い順位の自駒で取り、その直後にその駒を相手が合法に取り返せるならtrue。
// ・ 駒取りでなければfalse。順位は移動前の成りを含む駒の種類で比べる。
