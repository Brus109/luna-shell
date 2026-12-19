param(
    [Parameter(Mandatory=$true)][string]$BeforeDirectory,
    [Parameter(Mandatory=$true)][string]$AfterDirectory
)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$env:DOTNET_ROOT = Join-Path $root '.dotnet'
$output = Join-Path $root 'docs/performance'
New-Item -ItemType Directory -Force $output | Out-Null
foreach ($entry in @(@{ Dir=$BeforeDirectory; Name='before-clean' }, @{ Dir=$AfterDirectory; Name='after' })) {
    $exe = Join-Path $entry.Dir 'LunaShell.App.exe'
    $info = [System.Diagnostics.ProcessStartInfo]::new($exe)
    $info.UseShellExecute = $false
    $info.ArgumentList.Add('--profile')
    $info.ArgumentList.Add((Join-Path $output ($entry.Name + '.csv')))
    $process = [System.Diagnostics.Process]::Start($info)
    Write-Output ("{0} PID {1}" -f $entry.Name, $process.Id)
    $process.WaitForExit()
    if ($process.ExitCode -ne 0) { throw "Profile failed: $($entry.Name)" }
    $file = Join-Path $output ($entry.Name + '.csv')
    if (!(Test-Path $file)) { throw "Missing profile: $($entry.Name)" }
    $process.Dispose()
}
