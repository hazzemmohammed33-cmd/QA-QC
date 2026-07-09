param(
    [Parameter(Mandatory=$true)]
    [string]$PackageRoot,
    [string]$RevitVersion = "2024",
    [switch]$Execute
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$manifestScript = Join-Path $repoRoot "scripts\generate-addin-manifest.ps1"

$package = (Resolve-Path -LiteralPath $PackageRoot).Path
$sourceDll = Join-Path $package "BimQaQc.RevitAddin.dll"
$sourceProfiles = Join-Path $package "profiles"
$sourceManifest = Join-Path $package "BimQaQc.addin"
$sourceIcons = Join-Path $package "Resources\Icons"

# Install manifest path: %AppData%\Autodesk\Revit\Addins\2024
# Install profiles path: %AppData%\BimQaQc\Profiles
$addinManifestDir = Join-Path $env:AppData "Autodesk\Revit\Addins\$RevitVersion"
$addinBinaryDir = Join-Path $env:AppData "BimQaQc\Addins\$RevitVersion"
$profileInstallDir = Join-Path $env:AppData "BimQaQc\Profiles"
$targetManifest = Join-Path $addinManifestDir "BimQaQc.addin"
$targetDll = Join-Path $addinBinaryDir "BimQaQc.RevitAddin.dll"

if (-not (Test-Path -LiteralPath $sourceDll)) {
    throw "Package is missing BimQaQc.RevitAddin.dll: $sourceDll"
}

if (-not (Test-Path -LiteralPath $sourceManifest)) {
    throw "Package is missing BimQaQc.addin: $sourceManifest"
}

if (-not (Test-Path -LiteralPath $sourceProfiles)) {
    throw "Package is missing profiles directory: $sourceProfiles"
}

if (-not (Test-Path -LiteralPath $sourceIcons)) {
    throw "Package is missing ribbon icons directory: $sourceIcons"
}

Write-Output "PackageRoot: $package"
Write-Output "Add-in manifest target: $targetManifest"
Write-Output "Add-in binary target: $targetDll"
Write-Output "Profiles target: $profileInstallDir"

if (-not $Execute) {
    Write-Output "Dry run only. Re-run with -Execute to install files."
    exit 0
}

New-Item -ItemType Directory -Path $addinManifestDir -Force | Out-Null
New-Item -ItemType Directory -Path $addinBinaryDir -Force | Out-Null
New-Item -ItemType Directory -Path $profileInstallDir -Force | Out-Null
New-Item -ItemType Directory -Path (Join-Path $addinBinaryDir "Resources\Icons") -Force | Out-Null

Get-ChildItem -LiteralPath $package -File |
    Where-Object { $_.Name -ne "BimQaQc.addin" } |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $addinBinaryDir $_.Name) -Force
    }

Get-ChildItem -LiteralPath $sourceProfiles -Filter "*.json" -File |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $profileInstallDir $_.Name) -Force
    }

Get-ChildItem -LiteralPath $sourceIcons -Filter "*.png" -File |
    ForEach-Object {
        Copy-Item -LiteralPath $_.FullName -Destination (Join-Path $addinBinaryDir "Resources\Icons\$($_.Name)") -Force
    }

& $manifestScript `
    -AssemblyPath $targetDll `
    -OutputPath $targetManifest

Write-Output "BIM QA/QC Inspector installed for Revit $RevitVersion."
Write-Output "Rollback: delete $targetManifest and optionally delete $addinBinaryDir."
