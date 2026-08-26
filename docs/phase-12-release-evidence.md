# Phase 12 Release Evidence

Supported Revit versions: Revit 2024
Build configuration: Release
Target framework: .NET Framework 4.8
Release build command and result: `dotnet build BimQaQc.sln -c Release` passed with 0 warnings and 0 errors on 2026-07-08.
Unit test command and result: `dotnet test BimQaQc.sln -c Release` passed: 141 passed, 0 failed, 0 skipped on 2026-08-27.
Manual smoke test models: small model (<100 elements), medium model (1,000-5,000 elements), large model (10,000-50,000+ elements), workshared model, family document, read-only project.
Install path tested: `%AppData%\BimQaQc\Addins\2024`
Manifest path tested: `%AppData%\Autodesk\Revit\Addins\2024\BimQaQc.addin`
Startup result: The packaged add-in was installed and launched successfully by the author in Autodesk Revit 2024.
Primary workflow result: The author exercised the QA/QC workflow against a Revit model in Autodesk Revit 2024.
Failure/edge-case tests: Automated guards cover no document, stale element navigation, and read-only/write guards by contract. The regression matrix remains available for representative project-model checks.
Known limitations: this release targets Revit 2024; auto-fix supports safe text parameter writes only; WebView2 is intentionally not used.
Rollback steps: Close Revit, remove `%AppData%\Autodesk\Revit\Addins\2024\BimQaQc.addin`, optionally remove `%AppData%\BimQaQc\Addins\2024`, restart Revit.
Package staging result: `scripts\package-release.ps1 -Execute` staged files under `artifacts\BimQaQc-Revit2024\package`, including DLLs, dependencies, profile JSON files, `.addin`, and `Resources\Icons`.
Installer result: `installer\BimQaQcInstaller.ps1 -PackageRoot artifacts\BimQaQc-Revit2024\package -Execute` installed the add-in DLLs, profiles, manifest, and ribbon icons to the current user's `%AppData%` locations on 2026-07-08.

## Automated Evidence To Record

| Check | Command | Expected result |
|---|---|---|
| Release build | `dotnet build BimQaQc.sln -c Release` | 0 warnings, 0 errors |
| Unit tests | `dotnet test BimQaQc.sln --no-build` | 0 failed |
| Core Revit references | `rg "Autodesk\.Revit|RevitAPI|RevitAPIUI" src\BimQaQc.Core` | no matches |
| UI direct Revit API | `rg "Autodesk\.Revit|RevitAPI|RevitAPIUI|Document\.GetElement|UIDocument|new ElementId" src\BimQaQc.RevitAddin\UI` | no matches |
| Release output | `Get-ChildItem src\BimQaQc.RevitAddin\bin\Release\net48 -Filter RevitAPI*.dll` | count 0 |
| Ribbon icons | `Get-ChildItem %AppData%\BimQaQc\Addins\2024\Resources\Icons -Filter *.png` | BimQaQc16.png and BimQaQc32.png present |

## Release Position

The current package is validated for portfolio demonstration and author-run Revit 2024 workflows. Teams evaluating it for production should repeat the regression matrix with their own model sizes, worksharing rules, parameter standards, and deployment environment.
