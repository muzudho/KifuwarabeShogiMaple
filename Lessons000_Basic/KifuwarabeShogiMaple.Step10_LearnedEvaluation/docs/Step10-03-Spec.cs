// TODO[Step10-03]-[01]: ■ 仕様：Probabilitiesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs
// メンバー: Probabilities
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ Positionと重複のない候補一覧を受け取り、候補→doubleの辞書を返す。
// ・ 各候補の特徴に対応する重みの合計からsoftmax確率を求める。未知の特徴の重みは0。
// ・ 候補０個なら空辞書。大きな点数でも指数計算があふれにくい形で計算し、確率の合計を1にする。局面・モデル・候補は変更しない。
