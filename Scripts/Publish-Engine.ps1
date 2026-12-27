param([string]$Runtime = 'win-x64')
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot -Parent
$projectPath = Join-Path $repo 'KifuwarabeShogiMaple.Reference/KifuwarabeShogiMaple.Reference.csproj'
[xml]$versionProperties = Get-Content -Raw -LiteralPath (Join-Path $repo 'KifuwarabeShogiMaple.Reference/Version.props')
$version = [string]$versionProperties.Project.PropertyGroup.Version
$name = "KifuwarabeShogiMaple-v$version-$Runtime"
$destination = Join-Path $repo "artifacts/$name"
if (Test-Path -LiteralPath $destination) { throw "Output already exists: $destination" }
dotnet publish $projectPath -c Release -r $Runtime --self-contained true -o $destination
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish failed' }
$zip = "$destination.zip"
if (Test-Path -LiteralPath $zip) { throw "Archive already exists: $zip" }
Compress-Archive -Path (Join-Path $destination '*') -DestinationPath $zip
$digest = (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath "$zip.sha256" -Value "$digest  $name.zip" -Encoding ascii
Write-Output $zip
