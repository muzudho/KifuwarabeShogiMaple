using System.Globalization;

// NODE[18]: １つのアプリケーションの入口。検証用コマンドかUSI通信を起動する。
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (DevelopmentCommands.TryRun(args))
    return;

UsiProtocol.Run();
