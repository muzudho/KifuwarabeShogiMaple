// TODO[Step05-22]-[01]: ■ 仕様：LegalMovesの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs
// メンバー: LegalMoves
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ allowDropsは駒打ちも列挙するかのbool。既定値はtrue。戻り値はMoveの列挙。
// ・ 手番側の移動と許可された駒打ちを列挙する。自駒のあるマスへの移動、玉の捕獲、自玉に王手が残る手を除く。
// ・ 成りの範囲、行き所のない駒、二歩、打ち歩詰めを守る。allowDrops=falseなら盤上の移動だけ。元の局面を変更しない。
