// TODO[Step09-10]-[01]: ■ 仕様：FilterPromotionChoicesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step09_PracticeOptions/BeginnerStrategies.cs
// メンバー: FilterPromotionChoices
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 合法手のMove配列を受け取り、候補の配列を返す。
// ・ 同じ移動先への成り・不成りが両方ある場合、歩・角・飛は成り、香は奥から２段目なら成りを優先する。
// ・ 桂は不成りの有用な利きを残せるかで選ぶ。ほかの種類や片方しか合法でない手、駒打ちはそのまま残す。
