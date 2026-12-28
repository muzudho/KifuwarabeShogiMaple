// TODO[Step07-05]-[01]: ■ 仕様：Candidatesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step07_MaterialGain/MaterialGainPolicy.cs
// メンバー: Candidates
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 引数なし。戻り値はMoveの列挙。
// ・ 全合法手の１手後を元の手番側から見て評価し、最高点の候補をすべて返す。
// ・ 同点を１手に絞らない。合法手０個なら空の候補。ランダム選択は継承元のChooseMoveの担当。
