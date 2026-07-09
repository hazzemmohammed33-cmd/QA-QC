param(
    [Parameter(Mandatory=$true)]
    [string]$Name,

    [Parameter(Mandatory=$true)]
    [string]$AssemblyPath,

    [Parameter(Mandatory=$true)]
    [string]$FullClassName,

    [Parameter(Mandatory=$true)]
    [string]$AddInId,

    [Parameter(Mandatory=$true)]
    [string]$VendorId,

    [Parameter(Mandatory=$true)]
    [string]$OutputPath,

    [ValidateSet("Command", "Application")]
    [string]$Type = "Application"
)

$xml = @"
<?xml version="1.0" encoding="utf-8" standalone="no"?>
<RevitAddIns>
  <AddIn Type="$Type">
    <Name>$Name</Name>
    <Assembly>$AssemblyPath</Assembly>
    <AddInId>$AddInId</AddInId>
    <FullClassName>$FullClassName</FullClassName>
    <VendorId>$VendorId</VendorId>
    <VendorDescription>$VendorId</VendorDescription>
  </AddIn>
</RevitAddIns>
"@

$directory = Split-Path -Parent $OutputPath
if ($directory -and -not (Test-Path $directory)) {
    New-Item -ItemType Directory -Path $directory | Out-Null
}

Set-Content -Path $OutputPath -Value $xml -Encoding UTF8
Write-Output "Created manifest: $OutputPath"

