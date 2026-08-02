# BIM QA/QC Inspector

BIM QA/QC Inspector is a Revit 2024 add-in for turning repeatable model-review requirements into configurable checks. It scans Revit element data against JSON QA profiles, organizes the resulting issues, and gives reviewers a WPF workspace for model-health review, navigation, reporting, and carefully constrained fixes.

> This repository is an internal-pilot codebase. The current implementation targets Autodesk Revit 2024 and .NET Framework 4.8; runtime installation and model scanning have not been independently verified from this repository audit.

## The problem

Manual BIM review is difficult to standardize: requirements are scattered across delivery documents, the same checks are repeated, and findings can be hard to trace across review cycles. This project separates reusable QA rules from the Revit-facing UI so teams can define profiles, scan element snapshots consistently, and preserve review results outside the model.

## Verified capabilities

- Loads JSON profiles for General Model QA, Coordination QA, IFC Export QA, and Pre-Delivery QA.
- Evaluates required values, naming and regular-expression formats, numeric ranges, and allowed values.
- Produces severity- and discipline-tagged issues from Revit element snapshots.
- Calculates a model-health score and groups issues for review.
- Provides Revit ribbon access and WPF views for the dashboard, scan workflow, issue details, navigation, rule building, and settings.
- Queues select, zoom, and isolate actions through Revit external events.
- Exports CSV and HTML reports.
- Persists issue status and scan history through JSON-backed infrastructure services.
- Includes preview-oriented casing, default-value, and whitespace fixes with supporting contracts and tests.
- Includes xUnit tests using FluentAssertions for core and infrastructure behavior.

## Technology

- C# with SDK-style .NET Framework 4.8 projects
- Autodesk Revit 2024 API
- WPF via `Microsoft.NET.Sdk.WindowsDesktop`
- Newtonsoft.Json 13.0.3
- CsvHelper 30.0.1
- xUnit, FluentAssertions, and Microsoft.NET.Test.Sdk

## Architecture and workflow

```text
Revit ribbon command
        |
        v
WPF Inspector -> external-event dispatcher -> Revit element collector
                                                |
                                                v
JSON profile -> rule engine -> issues + health score
                                |
                                +-> JSON status/history
                                +-> CSV/HTML reports
                                +-> preview-oriented fixes
```

The solution keeps Revit API work at the application boundary:

| Project | Responsibility |
| --- | --- |
| `BimQaQc.Core` | Rules, profiles, scan contracts, issue models, scoring, reporting, and fix contracts. |
| `BimQaQc.Infrastructure` | JSON persistence, settings, profile files, issue status, and scan history. |
| `BimQaQc.RevitAddin` | Revit collection/navigation, external events, ribbon integration, and the WPF UI. |
| `BimQaQc.Core.Tests` | Unit and contract coverage for core and infrastructure behavior. |

At runtime, Revit loads `BimQaQc.RevitAddin.App`. The **Open Inspector** ribbon command opens the UI, which sends Revit-sensitive requests through the external-event dispatcher. The collector creates element snapshots, the rule engine evaluates the selected profile, and the results can be reviewed, persisted, or exported.

## Repository structure

| Path | Contents |
| --- | --- |
| [`BimQaQc.sln`](BimQaQc.sln) | Solution containing three production projects and one test project. |
| [`src/BimQaQc.Core`](src/BimQaQc.Core) | Domain rules, profiles, scanning models, scoring, reports, and fixes. |
| [`src/BimQaQc.Infrastructure`](src/BimQaQc.Infrastructure) | File-backed settings, profiles, issue status, and history. |
| [`src/BimQaQc.RevitAddin`](src/BimQaQc.RevitAddin) | Revit entry points, API adapters, external events, WPF views, and resources. |
| [`tests/BimQaQc.Core.Tests`](tests/BimQaQc.Core.Tests) | xUnit and FluentAssertions test project. |
| [`profiles`](profiles) | Bundled QA profile definitions. |
| [`scripts`](scripts) | Portable manifest generation and release-package staging. |
| [`installer`](installer) | AppData-based installation script. |
| [`docs`](docs) | Architecture, safety, contract, test, and release notes. |

## Build and install for Revit 2024

### Prerequisites

- Autodesk Revit 2024
- A Windows build environment capable of targeting .NET Framework 4.8
- PowerShell and the .NET CLI

The add-in project resolves `RevitAPI.dll` and `RevitAPIUI.dll` from `C:\Program Files\Autodesk\Revit 2024\` by default. If Revit is installed elsewhere, pass the MSBuild property when building:

```powershell
dotnet build .\BimQaQc.sln -c Release -p:RevitInstallDir="D:\Autodesk\Revit 2024\"
```

Then stage that existing Release build without rebuilding against the default Revit path:

```powershell
powershell -File .\scripts\package-release.ps1 -Execute -SkipBuild
```

With Revit in the default location, build and stage the package from the repository root:

```powershell
dotnet build .\BimQaQc.sln -c Release
powershell -File .\scripts\package-release.ps1 -Execute
```

The default staged package is `artifacts\BimQaQc-Revit2024\package`. Install it for the current Windows user:

```powershell
powershell -File .\installer\BimQaQcInstaller.ps1 `
  -PackageRoot .\artifacts\BimQaQc-Revit2024\package `
  -Execute
```

The installer places the manifest in `%AppData%\Autodesk\Revit\Addins\2024`, add-in binaries in `%AppData%\BimQaQc\Addins\2024`, and profiles in `%AppData%\BimQaQc\Profiles`. Restart or open Revit, then use the BIM QA/QC Inspector ribbon command.

The tracked [`src/BimQaQc.RevitAddin/Resources/BimQaQc.addin`](src/BimQaQc.RevitAddin/Resources/BimQaQc.addin) contains an author-machine Debug DLL path and is not portable. Use the generator, packaging, and installer scripts above for an AppData-targeted manifest.

## Current status and limitations

- The repository documentation describes an internal pilot and a Revit 2024 smoke-test matrix.
- Compatibility beyond Revit 2024 is not established here.
- The audit supporting this README did not execute Revit, install the add-in, scan a model, or run the test suite.
- The fix workflow is deliberately constrained and preview-oriented; it is not a general-purpose model mutation engine.
- No GitHub release asset or externally verified deployment is documented.

## Roadmap and proof still needed

- Run and publish a reproducible clean-machine build, install, and Revit 2024 smoke-test record.
- Add anonymized ribbon, inspector, and issue-review visuals.
- Add a non-sensitive sample scan result with matching HTML and CSV exports.
- Record a concise install-to-first-scan walkthrough.
- Publish a clear compatibility and support statement.

## Author

Built by [Hazem Mohamed](https://github.com/hazzemmohammed33-cmd). Connect on [LinkedIn](https://www.linkedin.com/in/hazem-mohamed-aec/).
