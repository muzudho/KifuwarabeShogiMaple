// TODO[Step09-08]-[01]: ■ 仕様：CanCaptureImmediatelyの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: CanCaptureImmediately
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ マスtargetを受け取り、boolを返す。
// ・ targetの相手駒を、手番側が次の１手で合法に取れるならtrue。
// ・ 空マス・自駒・玉はfalse。強制成りの条件と、自玉が王手になる取り方の除外を含む。
