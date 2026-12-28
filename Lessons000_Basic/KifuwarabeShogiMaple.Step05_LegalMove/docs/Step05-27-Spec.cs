// TODO[Step05-27]-[01]: ■ 仕様：FromCommandの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.cs
// メンバー: FromCommand
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ positionという語を除いた語の配列を受け取り、Positionを返す。
// ・ startposまたはsfenの初期局面と、任意のmoves以降の指し手列を適用した現在局面を返す。
// ・ 初期局面の後に語が続くなら最初はmoves。書式の不正や合法でない手はFormatException。入力配列は変更しない。
