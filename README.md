# KifuwarabeShogiMaple

きふわらべ Maple は、C# と .NET 8 で作る将棋の USI 思考エンジンです。ノート PC 上での開発を前提とし、初期版は駒の損得と王手を評価して１手を選びます。学習モデル、GPU、外部 DLL は不要です。

## 起動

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
