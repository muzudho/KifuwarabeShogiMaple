// TODO[Step05-15]-[01]: ■ 仕様：ReadCommandStartの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step05_LegalPosition/Position.cs
// メンバー: ReadCommandStart
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ positionという語を除いた語の配列を受け取る。戻り値は局面と次に読む添字のタプル。
// ・ startposなら次の添字は1。sfenなら盤面・手番・持ち駒・手数を受け取り、次の添字は5。
// ・ SFENの手数は１以上の整数。保持するGamePlyは手数-1。それ以外の先頭語や不正な手数はFormatException。
