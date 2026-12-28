// TODO[Step04-01]-[01]: ■ 仕様：Readの入出力・守る条件（必読）

// 対象: Engine/Foundation/Step04_SfenBoard/SfenBoard.cs
// メンバー: Read
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ SFENの盤面部分だけをstringで受け取り、Boardを返す。
// ・ /区切りで９段。1～9は連続する空マス数、PLNSGBRKと小文字版は駒、+は直後の駒の成りを表す。
// ・ 各段はちょうど９マス。成れる文字はPLNSBRと小文字版。段数、幅、駒文字、末尾の+などが不正ならFormatException。手番・持ち駒や局面の合法性はまだ検証しない。
