param(
    [Parameter(Mandatory=$true)]
    [string]$SourceDir,

    [Parameter(Mandatory=$true)]
    [string]$OutputDir,

    [switch]$Execute
)

if (-not (Test-Path $SourceDir)) {
    throw "SourceDir does not exist: $SourceDir"
}

$resolvedSource = (Resolve-Path $SourceDir).Path
$resolvedOutput = $OutputDir

Write-Output "Source: $resolvedSource"
Write-Output "Output: $resolvedOutput"

if (-not $Execute) {
    Write-Output "Dry run only. Re-run with -Execute to copy files."
    Get-ChildItem -Path $resolvedSource -Recurse -File | Select-Object FullName
    exit 0
}

if (-not (Test-Path $resolvedOutput)) {
    New-Item -ItemType Directory -Path $resolvedOutput | Out-Null
}

Copy-Item -Path (Join-Path $resolvedSource "*") -Destination $resolvedOutput -Recurse -Force
Write-Output "Release files copied."
