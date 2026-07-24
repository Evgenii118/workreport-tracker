param(
    [string]$Runtime = "win-x64",
    [string]$Configuration = "Release",
    [string]$InnoSetupCompiler = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$publishScript = Join-Path $PSScriptRoot "publish-win.ps1"
$installerScript = Join-Path $root "installer\WorkReportTracker.iss"
$brandingDir = Join-Path $root "assets\branding"
$publishDir = Join-Path $root "artifacts\publish\$Runtime"

function Resolve-InnoSetupCompiler {
    param([string]$PreferredPath)

    $candidates = @(
        $PreferredPath,
        "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
        "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
        "${env:LocalAppData}\Programs\Inno Setup 6\ISCC.exe"
    ) | Where-Object { $_ -and $_.Trim() -ne "" } | Select-Object -Unique

    foreach ($candidate in $candidates) {
        if (Test-Path $candidate) {
            return $candidate
        }
    }

    return $null
}

$resolvedCompiler = Resolve-InnoSetupCompiler -PreferredPath $InnoSetupCompiler

if (-not $resolvedCompiler) {
    throw @"
Inno Setup Compiler was not found.

Install Inno Setup 6, or run the script with an explicit path:

powershell -ExecutionPolicy Bypass -File .\scripts\build-installer.ps1 -InnoSetupCompiler "C:\Path\To\ISCC.exe"
"@
}

if (-not (Test-Path $brandingDir)) {
    throw "Installer branding directory was not found: $brandingDir"
}

& $publishScript -Runtime $Runtime -Configuration $Configuration

if (-not (Test-Path $publishDir)) {
    throw "Publish directory was not created: $publishDir"
}

$publishFiles = Get-ChildItem -Path $publishDir -Force -ErrorAction SilentlyContinue
if (-not $publishFiles) {
    throw "Publish directory is empty: $publishDir"
}

& $resolvedCompiler "/DMyPublishDir=$publishDir" $installerScript

if ($LASTEXITCODE -ne 0) {
    throw "Inno Setup compilation failed with exit code $LASTEXITCODE"
}

Write-Host ""
Write-Host "Installer created in artifacts\installer"
