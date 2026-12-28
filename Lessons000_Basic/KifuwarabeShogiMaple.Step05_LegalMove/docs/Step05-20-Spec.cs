// TODO[Step05-20]-[01]: ■ 仕様：Applyの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs
// メンバー: Apply
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 正常なMoveを受け取り、１手後の新しいPositionを返す。
// ・ 移動・駒打ち・捕獲・成りを反映する。取った駒は成りを戻して持ち駒へ加える。手番を反転し、GamePlyを１増やす。
// ・ 元の盤・持ち駒を変更しない。渡す手の合法性は呼び出し側で確認済みという前提。
