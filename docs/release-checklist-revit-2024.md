# Release Checklist - Revit 2024

## Build

- Release configuration builds successfully.
- `BimQaQc.RevitAddin.dll`, `BimQaQc.Core.dll`, `BimQaQc.Infrastructure.dll`, Newtonsoft.Json, CsvHelper, profiles, and `.addin` manifest are staged.
- Ribbon icon assets are staged under `Resources\Icons`.
- RevitAPI.dll is not copied.
- RevitAPIUI.dll is not copied.
- Manifest assembly path points to `%AppData%\BimQaQc\Addins\2024\BimQaQc.RevitAddin.dll`.
- Version target is Revit 2024 / .NET Framework 4.8.

## Safety Sweep

- Modeless UI uses ExternalEvent for Revit API work.
- Core project has no Autodesk.Revit, RevitAPI, or RevitAPIUI references.
- UI layer does not call `Document.GetElement`, `UIDocument`, or `new ElementId` directly.
- Transactions are only in request/service boundaries.
- Auto-fix uses TransactionGroup and reports changed/skipped/failed counts.
- read-only documents and read-only parameters are guarded.
- stale element navigation and deleted element fixes are handled with user-facing messages.
- family documents are blocked from project-only workflows.

## UI Quality Sweep

- Dashboard, Issues, Rule Builder, and Fix Preview have empty state, loading/progress state, error state, partial success, and stale element handling where applicable.
- Tables remain scannable at docked widths around 1000-1100 px.
- Buttons and labels do not overflow at the default 1120x720 window.
- Critical actions are visible and not hover-only.

## Packaging

- Run `scripts\package-release.ps1 -Execute`.
- Inspect `artifacts\BimQaQc-Revit2024\package`.
- Install with `installer\BimQaQcInstaller.ps1 -PackageRoot artifacts\BimQaQc-Revit2024\package -Execute`.
- Confirm `%AppData%\Autodesk\Revit\Addins\2024\BimQaQc.addin` exists.
- Confirm `%AppData%\BimQaQc\Addins\2024\Resources\Icons` contains `BimQaQc16.png` and `BimQaQc32.png`.
- Confirm `%AppData%\BimQaQc\Profiles` contains default profile JSON files.

## Rollback

This rollback path must be tested before internal pilot sign-off.

- Close Revit.
- Remove `%AppData%\Autodesk\Revit\Addins\2024\BimQaQc.addin`.
- Remove or rename `%AppData%\BimQaQc\Addins\2024`.
- Restart Revit and confirm add-in no longer loads.
