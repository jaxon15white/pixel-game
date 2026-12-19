# Copies the staged game (sprites + scripts) into the Unity project at .\unity.
# Run AFTER creating the project in Unity Hub (New project > Universal 2D > name: unity).
# Usage: powershell -ExecutionPolicy Bypass -File .\setup-unity-project.ps1

$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
$projectDir = Join-Path $root 'unity'
$stagingAssets = Join-Path $root 'unity-assets\Assets'

if (-not (Test-Path (Join-Path $projectDir 'ProjectSettings\ProjectVersion.txt'))) {
    Write-Host "No Unity project found at $projectDir." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Create one first:"
    Write-Host "  1. Open Unity Hub > Projects > New project"
    Write-Host "  2. Template: Universal 2D"
    Write-Host "  3. Project name: unity   (parent folder: $root)"
    Write-Host "  4. Click Create, wait for the editor to open once, then close it"
    Write-Host ""
    Write-Host "Then re-run this script."
    exit 1
}

Write-Host "Copying game assets into $projectDir ..."
Copy-Item -Path (Join-Path $stagingAssets '*') -Destination (Join-Path $projectDir 'Assets') -Recurse -Force

$gitignore = Join-Path $projectDir '.gitignore'
if (-not (Test-Path $gitignore)) {
    Copy-Item (Join-Path $root 'unity-assets\unity.gitignore') $gitignore
    Write-Host "Wrote $gitignore"
}

Write-Host ""
Write-Host "Done." -ForegroundColor Green
Write-Host "Open the project in Unity Hub and press Play."
Write-Host "Click a character, then move it with the Arrow keys (or WASD). ESC deselects."
