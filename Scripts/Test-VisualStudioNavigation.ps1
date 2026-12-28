#requires -Version 5.1
$ErrorActionPreference = 'Stop'
Add-Type -Path (Join-Path $PSScriptRoot 'VisualStudioAutomation.cs')
function Assert-Line([string] $Content, [string] $Text, [int] $Expected) {
    $actual = [Kifuwarabe.Lessons.VisualStudioAutomation]::FindUniqueLine($Content, $Text)
    if ($actual -ne $Expected) { throw "Expected line $Expected, got $actual" }
}
function Assert-Rejected([string] $Content, [string] $Text) {
    $rejected = $false
    try { [Kifuwarabe.Lessons.VisualStudioAutomation]::FindUniqueLine($Content, $Text) | Out-Null }
    catch { $rejected = $true }
    if (-not $rejected) { throw 'Expected missing, empty, or ambiguous search text to be rejected.' }
}
$token = 'TODO[Step01-01]-[00]:'
Assert-Line "// $token" $token 1
Assert-Line "first`n// $token`nlast" $token 2
Assert-Line "first`r`nsecond`r`n// $token" $token 3
Assert-Line "first`rsecond`r// $token" $token 3
Assert-Line "added`nadded`nfirst`n// $token" $token 4
Assert-Rejected '// TODO[Step01-02]-[00]:' $token
Assert-Rejected "// $token`n// $token" $token
Assert-Rejected 'anything' ''
Assert-Rejected 'aaa' 'aa'
Assert-Rejected 'todo[step01-01]-[00]:' $token
$tokens = $null
$errors = $null
[Management.Automation.Language.Parser]::ParseFile(
    (Join-Path $PSScriptRoot 'Open-VisualStudioLocation.ps1'), [ref] $tokens, [ref] $errors) | Out-Null
if ($errors.Count) { throw ($errors | Out-String) }
Write-Output 'PASS: 10 live-buffer search cases and launcher syntax; no Visual Studio was opened or edited.'
