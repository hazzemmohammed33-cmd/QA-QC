param(
    [string]$Configuration = "Release",
    [string]$RevitVersion = "2024",
    [string]$StagingRoot = "",
    [switch]$Execute,
    [switch]$SkipBuild
)

$ErrorActionPreference = "Stop"

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$repoRoot = Split-Path -Parent $scriptDir

if ([string]::IsNullOrWhiteSpace($StagingRoot)) {
    $StagingRoot = Join-Path $repoRoot "artifacts\BimQaQc-Revit$RevitVersion"
}

$resolvedRepo = (Resolve-Path -LiteralPath $repoRoot).Path
$packageRoot = Join-Path $StagingRoot "package"
$addinInstallAssembly = "%AppData%\BimQaQc\Addins\$RevitVersion\BimQaQc.RevitAddin.dll"
$manifestPath = Join-Path $packageRoot "BimQaQc.addin"
$addinOutput = Join-Path $repoRoot "src\BimQaQc.RevitAddin\bin\$Configuration\net48"
$profilesSource = Join-Path $repoRoot "profiles"
$profilesTarget = Join-Path $packageRoot "profiles"
$iconsSource = Join-Path $addinOutput "Resources\Icons"
$iconsTarget = Join-Path $packageRoot "Resources\Icons"

Write-Output "Repository: $resolvedRepo"
Write-Output "Configuration: $Configuration"
Write-Output "RevitVersion: $RevitVersion"
Write-Output "PackageRoot: $packageRoot"

if (-not $SkipBuild) {
    Write-Output "dotnet build BimQaQc.sln -Configuration Release"
    if ($Execute) {
        dotnet build (Join-Path $repoRoot "BimQaQc.sln") -c $Configuration
    }
}

if (-not (Test-Path -LiteralPath $addinOutput)) {
    throw "Release output does not exist: $addinOutput"
}

if (-not (Test-Path -LiteralPath $profilesSource)) {
    throw "Profiles directory does not exist: $profilesSource"
}

if (-not (Test-Path -LiteralPath $iconsSource)) {
    throw "Ribbon icons directory does not exist: $iconsSource"
}

if (-not $Execute) {
    Write-Output "Dry run only. Re-run with -Execute to stage package files."
    Write-Output "Would copy BimQaQc.RevitAddin.dll and dependencies from: $addinOutput"
    Write-Output "Would copy profiles from: $profilesSource"
    Write-Output "Would copy ribbon icons from: $iconsSource"
    Write-Output "Would generate manifest with assembly path: $addinInstallAssembly"
    Get-ChildItem -LiteralPath $addinOutput -File |
        Where-Object { $_.Name -notlike "RevitAPI*.dll" } |
        Select-Object FullName
    exit 0
}

$resolvedStagingParent = Split-Path -Parent $StagingRoot
if (-not (Test-Path -LiteralPath $resolvedStagingParent)) {
    New-Item -ItemType Directory -Path $resolvedStagingParent | Out-Null
}

$resolvedStagingParent = (Resolve-Path -LiteralPath $resolvedStagingParent).Path
if (-not $resolvedStagingParent.StartsWith($resolvedRepo, [System.StringComparison]::OrdinalIgnoreCase)) {
    throw "Refusing to write package outside repository artifacts area: $StagingRoot"
}

if (Test-Path -LiteralPath $StagingRoot) {
    $resolvedStaging = (Resolve-Path -LiteralPath $StagingRoot).Path
    if (-not $resolvedStaging.StartsWith($resolvedRepo, [System.StringComparison]::OrdinalIgnoreCase)) {
        throw "Refusing to clean package outside repository: $resolvedStaging"
    }

    Remove-Item -LiteralPath $StagingRoot -Recurse -Force
}

New-Item -ItemType Directory -Path $packageRoot | Out-Null
New-Item -ItemType Directory -Path $profilesTarget | Out-Null
New-Item -ItemType Directory -Path $iconsTarget | Out-Null

Get-ChildItem -LiteralPath $addinOutput -File |
    Where-Object { $_.Name -notlike "RevitAPI*.dll" -and $_.Extension -in ".dll", ".pdb", ".json", ".config" } |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $packageRoot $_.Name) -Force
    }

Get-ChildItem -LiteralPath $profilesSource -Filter "*.json" -File |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $profilesTarget $_.Name) -Force
    }

Get-ChildItem -LiteralPath $iconsSource -Filter "*.png" -File |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $iconsTarget $_.Name) -Force
    }

& (Join-Path $scriptDir "generate-addin-manifest.ps1") `
    -AssemblyPath $addinInstallAssembly `
    -OutputPath $manifestPath

$revitApiCopies = Get-ChildItem -LiteralPath $packageRoot -Filter "RevitAPI*.dll" -File -ErrorAction SilentlyContinue
if ($revitApiCopies.Count -gt 0) {
    throw "RevitAPI*.dll must not be staged in release package."
}

Write-Output "Release package staged: $packageRoot"
Write-Output "Run installer: installer\BimQaQcInstaller.ps1 -PackageRoot '$packageRoot' -Execute"
