// Step12: TODOの中身を実装してください。型・定数・フィールドの宣言は記入済みです。
using System.Globalization;

internal static class ReferenceApplication
{
    public static void Run(string[] args)
    {
        // 準備済み[Step12-02]：開発用コマンドと通常起動を振り分ける入口。（実装不要）
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (DevelopmentCommands.TryRun(args))
            return;
        UsiProtocol.Run();
    }
}
