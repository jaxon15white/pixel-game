# Installs the machine-wide prerequisites for developing this game:
# Unity Hub (via winget) and the VS Code C# extensions.
# Safe to re-run; skips anything already installed.
# Progress log: %TEMP%\pixelgame-setup.log

$log = Join-Path $env:TEMP 'pixelgame-setup.log'
Start-Transcript -Path $log -Force | Out-Null

$ErrorActionPreference = 'Continue'
Write-Output "=== pixel-game prereq setup started $(Get-Date -Format s) ==="

# If another winget run is still going (e.g. from a previous attempt), let it finish first.
$deadline = (Get-Date).AddMinutes(10)
while ((Get-Process winget -ErrorAction SilentlyContinue) -and (Get-Date) -lt $deadline) {
    Start-Sleep -Seconds 5
}

$hubExe = 'C:\Program Files\Unity Hub\Unity Hub.exe'
if (Test-Path $hubExe) {
    Write-Output 'UNITY HUB: already installed'
} else {
    Write-Output 'UNITY HUB: installing via winget (a UAC prompt may appear - click Yes)...'
    winget install --id Unity.UnityHub -e --silent --accept-package-agreements --accept-source-agreements --disable-interactivity
    Write-Output "HUB_EXIT=$LASTEXITCODE"
    Write-Output ("UNITY HUB present now: {0}" -f (Test-Path $hubExe))
}

$codeCmd = Join-Path $env:LOCALAPPDATA 'Programs\Microsoft VS Code\bin\code.cmd'
if (Test-Path $codeCmd) {
    Write-Output 'VSCODE EXTENSIONS: installing C# + Visual Studio Tools for Unity...'
    & $codeCmd --install-extension ms-dotnettools.csharp --install-extension visualstudiotoolsforunity.vstuc
    Write-Output "EXT_EXIT=$LASTEXITCODE"
} else {
    Write-Output 'VSCODE: code.cmd not found - install extensions manually (see README)'
}

Write-Output "=== ALL_DONE $(Get-Date -Format s) ==="
Stop-Transcript | Out-Null
