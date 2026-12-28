// TODO[Step01-03]-[01]: ■ 仕様：HandleCommandの入出力・守る条件（必読）

// 対象: Protocol/Step01_Resign/ResignUsiProgram.cs
// メンバー: HandleCommand
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 入力は空ではない語の配列。先頭がコマンド名。戻り値はbool。
// ・ usiにはid name {Name}、id author muzudho、usiokを順に別行で出力する。isreadyにはreadyokを１行出力する。
// ・ 通常のgoにはbestmoveと半角空白とChooseMoveの戻り値を１行で出力する。go mateにはcheckmate notimplementedを出力する。quitだけfalse、他は未知の語も含めtrue。positionはこの段階では無視する。
