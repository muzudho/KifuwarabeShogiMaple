// TODO[Step05-17]-[01]: ■ 仕様：PathClearの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.LegalMoves.cs
// メンバー: PathClear
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 正常な移動元・移動先と、その列差dx・行差dyを受け取り、boolを返す。
// ・ 直線上で出発マスと到着マスの間に駒がなければtrue。
// ・ 出発・到着マスの駒は途中の障害物として数えない。駒がその方向へ動けるかは別の判定。
