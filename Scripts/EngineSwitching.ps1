[CmdletBinding()]
param(
    [Parameter(Mandatory)][ValidateSet('Status','Deploy','Request')][string]$Action,
    [ValidateRange(1,9)][int]$Slot = 2,
    [string]$RootDirectory = 'D:\Projects\KifuwarabeShogiMapleBots\remote-match-switch',
    [string]$SourceDirectory,
    [string]$RequestId = ([guid]::NewGuid().ToString('N'))
)
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath($RootDirectory).TrimEnd('\','/')
$commonLayout = Join-Path (Split-Path $root -Parent) 'common-engine.json'
if (Test-Path -LiteralPath $commonLayout) {
    if ($Action -eq 'Status') { Get-Content -LiteralPath $commonLayout -Raw; return }
    throw 'This installation uses a common engine. Use OasisShogi/scripts/Publish-CommonEngines.ps1; binary slots are retired.'
}

function Inside([string]$path) {
    $full = [IO.Path]::GetFullPath($path)
    if (-not $full.StartsWith($root + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw 'Path escapes deployment root' }
    return $full
}
function Write-Atomic([string]$path, $value) {
    $temp = $path + '.' + [guid]::NewGuid().ToString('N') + '.tmp'
    try { [IO.File]::WriteAllText($temp, ($value | ConvertTo-Json -Depth 30), [Text.UTF8Encoding]::new($false)); [IO.File]::Move($temp,$path,$true) }
    finally { if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp } }
}
function Assert-Unused([string]$directory) {
    $prefix = [IO.Path]::GetFullPath($directory).TrimEnd('\','/') + [IO.Path]::DirectorySeparatorChar
    foreach ($process in @(Get-CimInstance Win32_Process -Filter "Name='KifuwarabeShogiMaple.exe'")) {
        if (-not $process.ExecutablePath) { throw 'Cannot establish running engine path; deployment refused' }
        if ($process.ExecutablePath.StartsWith($prefix,[StringComparison]::OrdinalIgnoreCase)) { throw 'Target slot is in use' }
    }
}
$configuration = Join-Path $root 'engine-switch.json'
if ($Action -eq 'Status') {
    $config = Get-Content -Raw -LiteralPath $configuration | ConvertFrom-Json
    $receipt = Join-Path $root 'request-primary-result.json'
    [ordered]@{ primary=$config.primary; pending=(Test-Path (Join-Path $root 'request-primary.json')); receipt= $(if(Test-Path $receipt){Get-Content -Raw $receipt | ConvertFrom-Json}else{$null}) } | ConvertTo-Json -Depth 10
    return
}
$gate = [IO.FileStream]::new((Join-Path $root 'engine-switch.lock'),[IO.FileMode]::OpenOrCreate,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None)
try {
    $config = Get-Content -Raw -LiteralPath $configuration | ConvertFrom-Json
    if (@($config.engines).Count -lt $Slot) { throw 'Slot is not configured' }
    $executable = [IO.Path]::GetFullPath([string]$config.engines[$Slot-1].path,$root)
    $destination = Split-Path $executable -Parent
    if ((Split-Path $root -Leaf) -eq 'remote-match-switch') {
        $expected = Join-Path (Split-Path $root -Parent) ('pod-remote-match\{0:D2}' -f $Slot)
        if ($destination -ne $expected) { throw 'Configured engine path does not match the remote pod' }
    } else { $destination = Inside $destination }
    if ((Test-Path -LiteralPath $destination) -and (Get-Item -LiteralPath $destination).LinkType) {
        throw 'Deployment requires the physical pod directory'
    }
    if ($Action -eq 'Deploy') {
        if (-not $SourceDirectory) { throw 'SourceDirectory is required' }
        Assert-Unused $destination
        $source = [IO.Path]::GetFullPath($SourceDirectory)
        foreach ($suffix in @('.exe','.dll','.deps.json','.runtimeconfig.json')) {
            if (-not (Test-Path -LiteralPath (Join-Path $source ('KifuwarabeShogiMaple' + $suffix)))) { throw 'Incomplete engine runtime' }
        }
        if ([int]$config.primary -eq $Slot) { throw 'Preserve the configured primary; deploy to an alternate slot first' }
        $stage = Inside (Join-Path $root ('.deploy-' + [guid]::NewGuid().ToString('N')))
        New-Item -ItemType Directory -Path $stage | Out-Null
        Get-ChildItem -LiteralPath $source -File | Where-Object { $_.Extension -in '.exe','.dll','.json' -and $_.Name -notlike '*.local.json' } | Copy-Item -Destination $stage
        Assert-Unused $destination
        if (Test-Path -LiteralPath $destination) {
            $backup = Inside (Join-Path $root ('Backups/' + $Slot + '-' + (Get-Date -Format yyyyMMdd-HHmmss) + '-' + [guid]::NewGuid().ToString('N')))
            New-Item -ItemType Directory -Path (Split-Path $backup -Parent) -Force | Out-Null
            [IO.Directory]::Move($destination,$backup)
        }
        [IO.Directory]::Move($stage,$destination)
        $hashes = @(Get-ChildItem -LiteralPath $destination -File | ForEach-Object { @{name=$_.Name;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()} })
        foreach ($file in $hashes) { if ((Get-FileHash -LiteralPath (Join-Path $source $file.name) -Algorithm SHA256).Hash.ToLowerInvariant() -ne $file.sha256) { throw 'Deployment hash mismatch' } }
        Write-Atomic (Join-Path $destination 'deployment.json') @{ schemaVersion=1; deployedAt=[DateTimeOffset]::Now.ToString('o'); files=$hashes }
        Write-Output "Deployed and verified slot $Slot. Primary unchanged."
    }
    else {
        $request = Join-Path $root 'request-primary.json'
        if (Test-Path -LiteralPath $request) { throw 'An external request is pending; do not overwrite another intent' }
        $executable = [IO.Path]::GetFullPath([string]$config.engines[$Slot-1].path,$root)
        $stem = Join-Path (Split-Path $executable -Parent) ([IO.Path]::GetFileNameWithoutExtension($executable))
        foreach ($file in @($executable,"$stem.dll","$stem.deps.json","$stem.runtimeconfig.json")) { if (-not (Test-Path -LiteralPath $file)) { throw 'Requested engine runtime is missing' } }
        Write-Atomic $request @{ 'request-primary'=$Slot; 'request-id'=$RequestId }
        Write-Output "Queued slot $Slot; request-id=$RequestId. Confirm receipt and running status after next launch."
    }
} finally { $gate.Dispose() }
