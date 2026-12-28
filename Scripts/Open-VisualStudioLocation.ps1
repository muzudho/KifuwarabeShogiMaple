#requires -Version 5.1
<#
.SYNOPSIS
Open a file and navigate to a TODO or line in an already running Visual Studio.
.EXAMPLE
pwsh -NoProfile -STA -File Scripts/Open-VisualStudioLocation.ps1 -FilePath D:/work/Example.cs -Todo Step01-01
.EXAMPLE
pwsh -NoProfile -STA -File Scripts/Open-VisualStudioLocation.ps1 -ListInstances
#>
[CmdletBinding(DefaultParameterSetName = 'Todo')]
param(
    [Parameter(Mandatory, ParameterSetName = 'Todo')]
    [Parameter(Mandatory, ParameterSetName = 'Line')]
    [Parameter(Mandatory, ParameterSetName = 'Text')]
    [string] $FilePath,
    [Parameter(Mandatory, ParameterSetName = 'Todo')]
    [ValidatePattern('^Step(?:[0-9]{2}|H{2,}[0-9]{3,})-(?:[0-9]{2}|H{2,}[0-9]{3,})$')]
    [string] $Todo,
    [Parameter(ParameterSetName = 'Todo')]
    [ValidateRange(0, 2147483647)]
    [int] $Subtask = 0,
    [Parameter(Mandatory, ParameterSetName = 'Line')]
    [ValidateRange(1, 2147483647)]
    [int] $Line,
    [Parameter(Mandatory, ParameterSetName = 'Text')]
    [ValidateNotNullOrEmpty()]
    [string] $Text,
    [Parameter(Mandatory, ParameterSetName = 'List')]
    [switch] $ListInstances,
    [ValidateRange(1, 2147483647)]
    [int] $VisualStudioProcessId,
    [string] $SolutionPath,
    [switch] $NoActivate
)
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

function Invoke-VsOperation([scriptblock] $Operation) {
    for ($attempt = 0; $attempt -lt 20; $attempt++) {
        try { return (& $Operation) }
        catch {
            $cause = $_.Exception
            $busy = $false
            while ($null -ne $cause) {
                if ($cause.HResult -in @(-2147418111, -2147417846)) { $busy = $true; break }
                $cause = $cause.InnerException
            }
            if (-not $busy -or $attempt -eq 19) { throw }
            Start-Sleep -Milliseconds 200
        }
    }
}

try {
    if ([Environment]::OSVersion.Platform -ne [PlatformID]::Win32NT) { throw 'This script requires Windows.' }
    if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') {
        throw 'Run PowerShell with -STA (for example: pwsh -NoProfile -STA -File ...).'
    }
    if (-not ('Kifuwarabe.Lessons.VisualStudioAutomation' -as [type])) {
        Add-Type -Path (Join-Path $PSScriptRoot 'VisualStudioAutomation.cs')
    }
    # Capture before opening any editor window. A launcher may already be foreground.
    $foregroundId = [Kifuwarabe.Lessons.VisualStudioAutomation]::Owner(
        [Kifuwarabe.Lessons.VisualStudioAutomation]::GetForegroundWindow())
    $visibleOrder = [Kifuwarabe.Lessons.VisualStudioAutomation]::VisibleProcessOrder()
    $instances = @([Kifuwarabe.Lessons.VisualStudioAutomation]::GetInstances())
    if ($instances.Count -eq 0) { throw 'No running Visual Studio DTE instance is accessible. Open Visual Studio first, using the same Windows account and elevation level.' }
    $normalizedSolution = if ($SolutionPath) { [IO.Path]::GetFullPath($SolutionPath) } else { $null }
    $candidates = @()
    foreach ($instance in $instances) {
        if ($VisualStudioProcessId -and $instance.ProcessId -ne $VisualStudioProcessId) { continue }
        try {
            $dte = $instance.Automation
            $openedSolution = Invoke-VsOperation { [string] $dte.Solution.FullName }
            if ($normalizedSolution -and (-not $openedSolution -or
                -not [string]::Equals([IO.Path]::GetFullPath($openedSolution), $normalizedSolution, [StringComparison]::OrdinalIgnoreCase))) { continue }
            $handle = (Get-Process -Id $instance.ProcessId).MainWindowHandle
            $rank = [Array]::IndexOf($visibleOrder, $instance.ProcessId)
            if ($rank -lt 0) { $rank = [int]::MaxValue }
            $candidates += [pscustomobject]@{
                ProcessId = $instance.ProcessId
                Solution = $openedSolution
                IsForeground = ($instance.ProcessId -eq $foregroundId)
                Rank = $rank
                WindowHandle = $handle
                Dte = $dte
            }
        }
        catch { Write-Warning ('Cannot inspect Visual Studio PID {0}: {1}' -f $instance.ProcessId, $_.Exception.Message) }
    }
    if ($candidates.Count -eq 0) { throw 'No accessible Visual Studio matches the specified PID/solution. No other instance will be used.' }
    $ordered = @($candidates | Sort-Object @{Expression='IsForeground';Descending=$true}, Rank, ProcessId)
    if ($ListInstances) {
        $ordered | Select-Object ProcessId, Solution, IsForeground, Rank
        return
    }
    if ($ordered.Count -gt 1 -and -not $ordered[0].IsForeground -and $ordered[0].Rank -eq [int]::MaxValue) {
        throw 'The frontmost Visual Studio cannot be determined. Specify -VisualStudioProcessId.'
    }
    $selected = $ordered[0]
    $path = (Resolve-Path -LiteralPath $FilePath).ProviderPath
    if (-not [IO.File]::Exists($path)) { throw 'FilePath must identify an existing file.' }
    $dte = $selected.Dte
    $document = Invoke-VsOperation {
        $null = $dte.ItemOperations.OpenFile($path, '{7651A700-06E5-11D1-8EBD-00A0C90F26EA}')
        $dte.ActiveDocument
    }
    if (-not [string]::Equals([IO.Path]::GetFullPath($document.FullName), $path, [StringComparison]::OrdinalIgnoreCase)) {
        throw 'The requested file did not become the active document. Navigation was stopped.'
    }
    $textDocument = Invoke-VsOperation { $document.Object('TextDocument') }
    # Read the live buffer, including unsaved edits. No Save/Edit/Insert calls are made.
    $content = Invoke-VsOperation { $textDocument.StartPoint.CreateEditPoint().GetText($textDocument.EndPoint) }
    if ($PSCmdlet.ParameterSetName -eq 'Todo') {
        $suffix = $Subtask.ToString('00', [Globalization.CultureInfo]::InvariantCulture)
        if ($Subtask -ge 100) { $suffix = ('H' * ($suffix.Length - 1)) + $suffix }
        $Text = 'TODO[' + $Todo + ']-[' + $suffix + ']:'
    }
    $targetLine = if ($PSCmdlet.ParameterSetName -eq 'Line') { $Line } else {
        [Kifuwarabe.Lessons.VisualStudioAutomation]::FindUniqueLine($content, $Text)
    }
    if ($targetLine -gt $textDocument.EndPoint.Line) { throw 'The specified line is beyond the end of the editor buffer.' }
    Invoke-VsOperation { $document.Activate() } | Out-Null
    $selection = $document.Selection
    Invoke-VsOperation { $selection.GotoLine($targetLine, $false) } | Out-Null
    Invoke-VsOperation { $selection.ActivePoint.TryToShow(1) } | Out-Null
    if ((Invoke-VsOperation { $selection.ActivePoint.Line }) -ne $targetLine) {
        throw 'Visual Studio did not move the caret to the requested line.'
    }
    if (-not $NoActivate) {
        if ([Kifuwarabe.Lessons.VisualStudioAutomation]::IsIconic($selected.WindowHandle)) {
            [Kifuwarabe.Lessons.VisualStudioAutomation]::ShowWindowAsync($selected.WindowHandle, 9) | Out-Null
        }
        [Kifuwarabe.Lessons.VisualStudioAutomation]::SetForegroundWindow($selected.WindowHandle) | Out-Null
    }
    Write-Output ('Opened PID {0}: {1}:{2}' -f $selected.ProcessId, $path, $targetLine)
}
catch {
    Write-Error -Message $_.Exception.Message -ErrorAction Continue
    exit 1
}
