// TODO[Step10-01]-[01]: ■ 仕様：PolicyFeaturesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step10_LearnedEvaluation/Position.LearnedEvaluation.cs
// メンバー: PolicyFeatures
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 正常なMoveを受け取り、特徴名のstring配列を返す。
// ・ piece、to、from、capture、promote、drop、checkの７種類。後手のマスは先手から見た同じ向きへ反転する。
// ・ キー形式はpiece:種類、to:種類:マス、from:種類:マス、capture:取る駒の種類、promote:True/False、drop:True/False、check:True/False。駒打ちの移動元は-1。元の局面は変更しない。
