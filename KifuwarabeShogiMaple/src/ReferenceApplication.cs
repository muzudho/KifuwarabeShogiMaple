using System.Globalization;

internal static class ReferenceApplication
{
    public static void Run(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        if (DevelopmentCommands.TryRun(args))
        {
            return;
        }

        UsiProtocol.Run();
    }
}
