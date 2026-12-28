// TODO[Step06-05]-[01]: ■ 仕様：HandleCommandの入出力・守る条件（必読）

// 対象: Protocol/Step06_RandomMove/RandomMoveUsiProgram.cs
// メンバー: HandleCommand
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 空ではないコマンドの語の配列を受け取り、続行可否のboolを返す。
// ・ usinewgameで平手初期局面に戻す。positionで残りの語から現在局面を更新し、どちらもtrueを返す。
// ・ positionがFormatExceptionになった場合は旧局面を保持し、info string と空白に続けて理由を出力して続行する。それ以外のコマンドはStep01の振る舞いを引き継ぐ。
