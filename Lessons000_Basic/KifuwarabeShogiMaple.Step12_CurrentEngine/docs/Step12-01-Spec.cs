// TODO[Step12-01]-[01]: ■ 仕様：Runの入出力・守る条件（必読）

// 対象: Protocol/Step12_CurrentEngine/UsiProtocol.cs
// メンバー: Run
// 実装前に必ず読み、入出力と守る条件を確認してください。
//
// ・ 標準入力でUSIコマンドを受信し、標準出力で応答する。戻り値なし。
// ・ usi→エンジン名・作者・option定義・usiok、isready→readyok。positionで局面、setoptionで設定を更新する。通常goはinfoとbestmoveを高々１回公開し、合法手なしはbestmove resign。
// ・ go mateはcheckmate notimplemented。go infinite/ponderでは結果を保留し、stop/ponderhitで１回公開する。quit・入力終端で終了。空行と未知のコマンドは読み飛ばす。具体的なoption名と既定値は同じdocsフォルダーのProtocolOptions.mdを必ず参照する。
