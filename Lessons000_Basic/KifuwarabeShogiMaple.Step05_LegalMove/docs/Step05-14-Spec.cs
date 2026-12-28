// TODO[Step05-14]-[01]: ■ 仕様：ReadSfenの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.cs
// メンバー: ReadSfen
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 盤面placement、手番turn、持ち駒inventoryをstringで受け取り、Positionを返す。
// ・ turnはbまたはw。持ち駒なしは-、枚数１は駒文字だけ、２枚以上は数値と駒文字。大文字は先手、小文字は後手。
// ・ 盤には双方の玉が１枚ずつ必要。手番、不正な持ち駒種類、同じ持ち駒種類の重複、1～18を外れる枚数や末尾の枚数だけはFormatException。盤面の書式も前段階の規則で検査する。
