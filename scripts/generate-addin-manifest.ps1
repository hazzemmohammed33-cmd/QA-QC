param(
    [string]$AssemblyPath = "$env:AppData\BimQaQc\Addins\2024\BimQaQc.RevitAddin.dll",
    [string]$OutputPath = "$env:AppData\Autodesk\Revit\Addins\2024\BimQaQc.addin"
)

$applicationAddInId = "6F3C6F88-EC66-4CB4-80D8-8E2E3E0AB3A7"
$commandAddInId = "07FE54F7-11C0-4C69-8F7B-3847DE7C2F38"
$vendorId = "BQQC"

$xml = @"
<?xml version="1.0" encoding="utf-8"?>
<RevitAddIns>
  <AddIn Type="Application">
    <Name>BIM QA/QC Inspector</Name>
    <Assembly>$AssemblyPath</Assembly>
    <AddInId>$applicationAddInId</AddInId>
    <FullClassName>BimQaQc.RevitAddin.App</FullClassName>
    <VendorId>$vendorId</VendorId>
    <VendorDescription>BIM QA/QC Inspector</VendorDescription>
  </AddIn>
  <AddIn Type="Command">
    <Text>Open Inspector</Text>
    <Description>Open the BIM QA/QC Inspector window.</Description>
    <Assembly>$AssemblyPath</Assembly>
    <AddInId>$commandAddInId</AddInId>
    <FullClassName>BimQaQc.RevitAddin.Commands.ShowQaPanelCommand</FullClassName>
    <VendorId>$vendorId</VendorId>
    <VendorDescription>BIM QA/QC Inspector</VendorDescription>
  </AddIn>
</RevitAddIns>
"@

$directory = Split-Path -Parent $OutputPath
if ($directory -and -not (Test-Path -LiteralPath $directory)) {
    New-Item -ItemType Directory -Path $directory | Out-Null
}

Set-Content -LiteralPath $OutputPath -Value $xml -Encoding UTF8
Write-Output "Created manifest: $OutputPath"
