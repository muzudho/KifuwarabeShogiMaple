[CmdletBinding()]
param([string]$RootDirectory='D:\Projects\KifuwarabeShogiMapleBots\remote-match-switch', [switch]$ValidateOnly)
$ErrorActionPreference='Stop'
$root=[IO.Path]::GetFullPath($RootDirectory)
$private=Join-Path $root 'practice.local.json'
if (-not (Test-Path -LiteralPath $private)) { throw 'Private practice configuration missing' }
$practiceConfiguration = Get-Content -LiteralPath $private -Raw -Encoding UTF8 | ConvertFrom-Json
$commonManifest = Join-Path (Split-Path $root -Parent) 'common-engine.json'
if (Test-Path -LiteralPath $commonManifest) {
    $commonEngine = (Get-Content -LiteralPath $commonManifest -Raw -Encoding UTF8 | ConvertFrom-Json).engine
    if ([IO.Path]::GetFullPath([string]$practiceConfiguration.engine,$root) -ne [IO.Path]::GetFullPath([string]$commonEngine)) {
        throw 'Practice configuration still selects a legacy engine. Point engine at the common-engine.json engine path.'
    }
    if ($practiceConfiguration.engineOptions.PSObject.Properties.Name -contains 'EngineSlot') {
        throw 'Practice configuration still selects EngineSlot; replace it with thinking options.'
    }
}
if (-not (Test-Path -LiteralPath $practiceConfiguration.engine -PathType Leaf)) { throw 'Configured engine is missing' }
if ($ValidateOnly) { Write-Output 'PASS: practice uses an existing common engine and thinking options; no connection started.'; return }

$gate=$null; $process=$null; $log=$null
try {
    $gate=[IO.FileStream]::new((Join-Path $root 'practice.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
    if (Test-Path -LiteralPath (Join-Path $root 'STOP')) { Write-Output 'Practice is stopped by STOP marker.'; return }
    if (@(Get-CimInstance Win32_Process -Filter "Name='OasisShogi.CsaConnector.exe'").Count) { Write-Output 'CSA connector already running; no duplicate login.'; return }
    $start=[Diagnostics.ProcessStartInfo]::new('dotnet')
    $start.UseShellExecute=$false; $start.CreateNoWindow=$true
    $start.RedirectStandardInput=$true; $start.RedirectStandardOutput=$true; $start.RedirectStandardError=$true
    $start.StandardInputEncoding=[Text.UTF8Encoding]::new($false); $start.StandardOutputEncoding=[Text.UTF8Encoding]::new($false)
    $start.ArgumentList.Add((Join-Path $root 'Connector/OasisShogi.CsaConnector.dll')); $start.ArgumentList.Add('--stdio')
    $process=[Diagnostics.Process]::Start($start)
    $errorOutput=$process.StandardError.ReadToEndAsync()
    $log=[IO.StreamWriter]::new((Join-Path $root ('practice-' + (Get-Date -Format yyyyMMdd-HHmmss) + '.log'))); $log.AutoFlush=$true
    $state=@{schemaVersion=1;supervisorPid=$PID;connectorPid=$process.Id;startedAt=[DateTimeOffset]::Now.ToString('o');state='starting'}
    $statePath=Join-Path $root 'practice-status.json'
    function Save-State { [IO.File]::WriteAllText($statePath,($state | ConvertTo-Json -Depth 10),[Text.UTF8Encoding]::new($false)) }
    Save-State
    $ready=$process.StandardOutput.ReadLineAsync().WaitAsync([TimeSpan]::FromSeconds(120)).GetAwaiter().GetResult()
    if (-not $ready -or ($ready | ConvertFrom-Json).kind -ne 'ready') { throw 'Connector did not become ready' }
    $process.StandardInput.WriteLine((@{version=1;requestId='practice';method='start';configPath=$private;mode='play-continuous'} | ConvertTo-Json -Compress)); $process.StandardInput.Flush()
    $read=$process.StandardOutput.ReadLineAsync(); $stopping=$false
    while (-not $process.HasExited) {
        if (-not $stopping -and (Test-Path -LiteralPath (Join-Path $root 'STOP'))) {
            $process.StandardInput.WriteLine('{"version":1,"requestId":"stop","method":"stop"}'); $process.StandardInput.Flush(); $stopping=$true
        }
        if (-not $read.IsCompleted) { Start-Sleep -Milliseconds 200; continue }
        $line=$read.GetAwaiter().GetResult(); if ($null -eq $line) { break }
        $log.WriteLine($line); $event=$line | ConvertFrom-Json
        if ($event.kind -eq 'status') { $state.state=$event.data.message; Save-State }
        if ($event.kind -eq 'recordSaved') { $state.lastRecord=$event.data.path; Save-State }
        if ($event.kind -eq 'gameCompleted') { $state.completedGames=$event.data.gameNumber; Save-State }
        if ($event.kind -eq 'completed' -or $event.kind -eq 'error') {
            $state.state='ended'; $state.result=$event.data; Save-State
            $process.StandardInput.WriteLine('{"version":1,"requestId":"exit","method":"goodbye"}'); $process.StandardInput.Flush()
        }
        $read=$process.StandardOutput.ReadLineAsync()
    }
    $process.WaitForExit(); $diagnostics=$errorOutput.GetAwaiter().GetResult()
    if ($diagnostics) { $log.WriteLine($diagnostics) }
    $state.state='stopped'; $state.exitCode=$process.ExitCode; Save-State
} finally {
    if ($process) { if (-not $process.HasExited) { try {$process.StandardInput.Close();$process.WaitForExit(10000)|Out-Null} catch {} }; $process.Dispose() }
    if ($log) { $log.Dispose() }; if ($gate) { $gate.Dispose() }
}
