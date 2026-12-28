// TODO[Step08-04]-[01]: ■ 仕様：FromCommandの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step08_RepetitionHistory/Position.History.cs
// メンバー: FromCommand
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 語の配列とtrackRepetitionsを受け取り、Positionを返す。
// ・ falseでは履歴なし版と同じ局面。trueでは初期局面を含め、各手後のキー・指した側・王手の有無を記録する。
// ・ 初期局面のMoverBlackはnull、Checkはfalse。入力の書式・指し手の不正は前段階と同じFormatException。
