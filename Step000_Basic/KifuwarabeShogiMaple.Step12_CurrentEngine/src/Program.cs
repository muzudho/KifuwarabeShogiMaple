using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

if (DevelopmentCommands.TryRun(args))
{
    return;
}

UsiProtocol.Run();
