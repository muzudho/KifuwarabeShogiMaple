// TODO[Step10-04]-[01]: ■ 仕様：Penaltiesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step10_LearnedEvaluation/AvoidPolicy.cs
// メンバー: Penalties
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ Positionと重複のない候補一覧を受け取り、候補→intの辞書を返す。
// ・ 最大確率との比率の自然対数を20倍して減点とし、下限-100で丸めて整数化する。最も高い確率の候補は0。
// ・ 確率の下限には1e-300を使う。整数への丸めはMath.Roundの既定動作。候補０個なら空辞書。
