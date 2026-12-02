# KifuwarabeShogiMaple

きふわらべ Maple は、C# と .NET 8 で作る将棋の USI 思考エンジンです。ノート PC 上での開発を前提とし、初期版は駒の損得と王手を評価して１手を選びます。学習モデル、GPU、外部 DLL は不要です。

## Windows 用の配布版

[GitHub Releases](https://github.com/muzudho/KifuwarabeShogiMaple/releases) から `KifuwarabeShogiMaple-v0.1.0-win-x64.zip` をダウンロードし、すべて解凍してください。
.NET ランタイムを同梱しているため、利用時に SDK やランタイムを別途インストールする必要はありません。
ZIP 内の DLL などは削除せず、`KifuwarabeShogiMaple.exe` と一緒に置いてください。

ゲームオアシスの共通エンジン登録対応版では、［エンジン登録］でこの `.exe` を選び、名前と作業フォルダー（解凍先）を設定して保存します。引数は空欄で構いません。
登録は実行ファイルの保存だけで、GTP/USI の判別は行いません。実際の対局には USI 対応のロビー・コネクターが必要です。
公開済みゲームオアシス v4.3.1 には、共通エンジン登録の変更はまだ含まれていません。

## 開発時の起動

```powershell
dotnet build -c Release
dotnet run -c Release --no-build
```

USI 対応 GUI には、Release 出力の実行ファイルを登録します。端末からは次のコマンドで動作を確認できます。

```text
usi
isready
usinewgame
position startpos moves 7g7f 3c3d
go
quit
```

初期版は `position startpos` と `position sfen` から局面を読み、成り、駒打ち、自玉の安全、二歩、打ち歩詰めを考慮して `bestmove` を返します。先読み、持ち時間の配分、千日手・入玉の判定、詰将棋探索は今後の実装項目です。

GUI と対局の進行は OasisShogi が担当します。両プロジェクトの接続には USI を使います。

## 配布物の生成と確認

```powershell
./Scripts/Publish-Engine.ps1
python ./Scripts/Test-Usi.py ./artifacts/KifuwarabeShogiMaple-v0.1.0-win-x64/KifuwarabeShogiMaple.exe
```

配布物と SHA-256 は `artifacts` に作成します。個人メモやローカル設定は含めません。

## Engine Switching（開発・実戦運用）

表示名は Kifuwarabe Shogi Maple Engine Switching。GameOasis.Shared/EngineSwitching を使う USI ラッパーをゲームオアシスの OasisShogi.Tools.UsiEngineSwitch に実装しています。１～９系を設定でき、EngineSlot=auto は最初の isready で次局要求を採用します。配布は Scripts/EngineSwitching.ps1、対局は Scripts/Run-Practice.ps1、詳細は docs-internal/ResearchCycle.md を参照してください。v0.1.1 は USI info の観測用更新で、まだ GitHub Release ではありません。


## 2026-12-03 の研究版

公開済み v0.1.1 の観測用更新と、この作業木の試験候補は区別します。現在の研究コードは相手の合法応手を一手読み、全候補の評価が完了した場合だけ深さ２の結果を採用します。葉で自玉の詰みが確認できた場合は通常の駒収支へ丸めません。探索上限は200msで、短いUSI時計を優先し、期限切れでは保持した合法候補へ戻ります。深い詰みや棋力改善を保証するものではありません。

配布先・要求・実戦採用・DLL SHAは `docs-internal/research-state.json` と `docs-internal/ResearchCycle.md` を参照してください。USIの表示版名だけから、試験候補と公開済み版を同一と判断しないでください。
