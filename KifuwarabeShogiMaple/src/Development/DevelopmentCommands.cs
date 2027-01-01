// NODE[19]: エンジンの研究・回帰検査コマンド
// 研究・検証用のコマンドライン引数を扱います。USI通信は Protocol/UsiProtocol.cs を参照してください。
internal static class DevelopmentCommands
{
    public static bool TryRun(string[] args)
    {
        if (args.Contains("--probe-protected-pawn-exchange"))
        {
            BeginnerPawnExchangeRegression.Run();
            return true;
        }
        if (args.Contains("--probe-forced-mate-in-three"))
        {
            ForcedMateInThreeRegression.Run();
            return true;
        }
        if (args.Contains("--probe-non-perpetual-repetition"))
        {
            NonPerpetualRepetitionRegression.Run();
            return true;
        }
        if (args.Contains("--probe-bishop-exchange"))
        {
            BishopExchangeRegression.Run();
            return true;
        }
        if (args.Contains("--probe-quiet-repetition"))
        {
            QuietFourfoldRegression.Run();
            return true;
        }
        if (args.FirstOrDefault() == "--budget-research")
        {
            BudgetResearch.Run();
            return true;
        }
        if (args.FirstOrDefault() == "--avoid-policy")
        {
            try
            {
                AvoidPolicyResearch.Run(args);
            }
            catch (Exception e) when (e is FormatException or System.Text.Json.JsonException or IOException or InvalidOperationException or KeyNotFoundException)
            {
                Console.Error.WriteLine(e.Message);
                Environment.ExitCode = 1;
            }
            return true;
        }
        if (args.Contains("--probe-perpetual-check"))
        {
            PerpetualResearch.Run(args.Length > 1 ? args[1] : null);
            return true;
        }
        if (args.Contains("--probe-move-policies"))
        {
            MovePolicyRegression.Run();
            return true;
        }
        if (args.Contains("--probe-legality"))
        {
            LegalityRegression.Run();
            return true;
        }
        if (args.Contains("--probe-budget"))
        {
            ThinkBudgetRegression.Run();
            return true;
        }
        return false;
    }
}
