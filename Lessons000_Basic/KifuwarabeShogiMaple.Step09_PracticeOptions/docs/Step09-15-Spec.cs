// TODO[Step09-15]-[01]: ■ 仕様：BeginnerCandidatesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: BeginnerCandidates
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 合法手配列とBeginnerMoveOptionsを受け取り、候補配列を返す。
// ・ 設定が無効または入力が空ならそのまま返す。有効な方策に応じ、成り・損な交換・即取り・駒取り・歩交換・香・中央の歩の優先を順に適用する。
// ・ 候補をすべてなくさない。王手中は香・中央の歩などの静かな優先を適用しない。序盤の中央の歩はGamePly<8かつ進んだ筋が２未満の場合に限る。
