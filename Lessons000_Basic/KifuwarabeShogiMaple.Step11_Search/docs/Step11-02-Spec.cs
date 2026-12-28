// TODO[Step11-02]-[01]: ■ 仕様：RootMovesの入出力・守る条件（必読）

// 対象: Engine/Policy/Step11_Search/Position.Search.cs
// メンバー: RootMoves
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 連続王手の反則を避けるかのboolを受け取り、Moveの列挙を返す。
// ・ falseなら全合法手。trueなら反則につながる候補を除いた代替手があればそれらを返す。
// ・ 除外候補がない場合や代替手がなくなる場合は全合法手を残す。
