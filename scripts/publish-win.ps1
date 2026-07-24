param(
    [string]$Runtime = "win-x64",
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $root "src\WorkReportTracker\WorkReportTracker.csproj"
$output = Join-Path $root "artifacts\publish\$Runtime"

Write-Host "Publishing WorkReport Tracker to $output"

New-Item -ItemType Directory -Force -Path $output | Out-Null

dotnet publish $project `
    -c $Configuration `
    -r $Runtime `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:DebugSymbols=false `
    -p:DebugType=None `
    -o $output

if ($LASTEXITCODE -ne 0) {
    throw "dotnet publish failed with exit code $LASTEXITCODE"
}

$publishedFiles = Get-ChildItem -Path $output -Force -ErrorAction SilentlyContinue
if (-not $publishedFiles) {
    throw "Publish output directory is empty: $output"
}

Write-Host ""
Write-Host "Done."
Write-Host "Published files: $output"
