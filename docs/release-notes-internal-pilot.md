# BIM QA/QC Inspector - Internal Pilot Release Notes

## Scope

This internal pilot targets Autodesk Revit 2024 on .NET Framework 4.8. The add-in provides a WPF modeless inspector for QA profile scanning, issue review, report export, scan history comparison, custom rule authoring, and safe text-parameter auto-fix previews.

## Included

- Revit ribbon entry: BIM QA/QC / Open Inspector.
- WPF Dashboard, Issues, Rule Builder, Settings navigation shell.
- ExternalEvent request boundary for scan, navigation, rule testing, report export, and auto-fix.
- Core rule engine and bundled profiles.
- CSV and HTML report export.
- JSON scan history and before/after comparison.
- Rule Builder profile editing.
- Safe Auto-Fix preview and guarded string parameter writes.
- Release packaging and user-scope installer scripts.
- Ribbon icon assets are packaged and installed beside the add-in binaries.

## Supported Scope

- The author has installed and run the add-in in Autodesk Revit 2024.
- Auto-fix is limited to safe text parameter writes.
- Type parameter writes are skipped in the MVP.
- SQLite is not included; MVP persistence uses JSON.
- WebView2 is intentionally not used.
- Large-model performance must be validated in Revit 2024 with representative project files.
- Worksharing ownership behavior must be manually validated before broader rollout.

## Install

1. Build/package with `scripts\package-release.ps1 -Execute`.
2. Install with `installer\BimQaQcInstaller.ps1 -PackageRoot artifacts\BimQaQc-Revit2024\package -Execute`.
3. Start Revit 2024. Use `docs\revit-2024-smoke-test-matrix.md` when validating a new machine or representative project model.

## Rollback

Close Revit, delete `%AppData%\Autodesk\Revit\Addins\2024\BimQaQc.addin`, optionally delete `%AppData%\BimQaQc\Addins\2024`, then restart Revit.

## Release Position

The package is suitable for portfolio demonstration and author-run Revit 2024 workflows. Production adoption should repeat the regression matrix against the team's own models, worksharing environment, and parameter standards.
