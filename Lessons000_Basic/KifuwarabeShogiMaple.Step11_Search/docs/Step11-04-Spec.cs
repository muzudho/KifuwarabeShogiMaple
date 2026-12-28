// TODO[Step11-04]-[01]: ■ 仕様：BestMoveの入出力・守る条件（必読）

// 対象: Engine/Policy/Step11_Search/Position.Search.cs
// メンバー: BestMove
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ millisecondsは0～1000、残りの引数は各方策・詰み・千日手の設定。戻り値はMove?。
// ・ 合法手がなければnull。あれば合法手を返す。Materialの評価と有効な方策を使い、１手読み・全応手の比較・有効な追加確認の完了した結果を採用する。
// ・ 範囲外のmillisecondsはArgumentOutOfRangeException。時間切れでも未検証の手や不必要な投了に替えない。LastScore・LastNodes・LastDepth・LastTimedOutを更新する。詰みの点数は通常の駒得より優先し、千日手をまたいで詰みを証明しない。
