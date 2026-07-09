# BIM QA/QC Inspector Architecture Contract

## Phase 0 Scope

Feature: BIM QA/QC Inspector Revit 2024 add-in foundation.
User workflow: A Revit user will open the add-in from a ribbon command, run QA scans, review issues, navigate to elements, export reports, and later apply safe fixes.
Revit entry point: `BimQaQc.RevitAddin` will own `IExternalApplication`, ribbon registration, and `IExternalCommand` classes. Phase 0 only creates the project boundary.
UI surface: Modeless WPF window in Phase 1, following the MVP recommendation in `implementation_plan.md`.
Revit API operations: Revit API references are isolated to `BimQaQc.RevitAddin`. Actual collection, navigation, transactions, and ExternalEvent handling begin in later phases.
Core/domain services: `BimQaQc.Core` will own profiles, rules, issue models, scan DTOs, scoring, fixes, and report models. It must never reference `Autodesk.Revit.*`.
Data contracts/DTOs: Snapshot DTOs such as `ElementSnapshot`, `ScanOptions`, `ScanResult`, and `QaIssue` are planned for Phase 3 and Phase 4.
Persistence: `BimQaQc.Infrastructure` will own JSON file storage, settings, logging, scan history, and profile/report file stores.
Transactions: No transactions in Phase 0. Future write operations will live in Revit services and use named `Transaction` or `TransactionGroup` scopes.
ExternalEvent needs: Modeless UI actions will be routed through `RevitRequestDispatcher` and `IExternalEventHandler` from Phase 2 onward.
Testing strategy: `BimQaQc.Core.Tests` runs outside Revit. Phase 0 includes an architecture boundary test proving `Core` has no Revit API references.
Known edge cases: Revit install path may vary by machine; Phase 0 uses a `RevitInstallDir` MSBuild property defaulting to `C:\Program Files\Autodesk\Revit 2024\`.

## Layering Rules

`BimQaQc.RevitAddin` references Revit API and adapts Revit context into the application. It may reference `Core` and `Infrastructure`.

`BimQaQc.Core` contains pure domain code and DTOs. It must not reference Revit API, WPF, file-system persistence, or UI state.

`BimQaQc.Infrastructure` references `Core` and owns storage, settings, logging, and file IO. It does not own feature decisions.

`BimQaQc.Core.Tests` references `Core` and tests domain behavior without requiring Revit.

## Patterns Selected

Command entry point: Future Revit commands keep `Execute` thin, validate context, and delegate.

Dispatcher plus ExternalEvent: Future modeless UI operations queue typed requests before touching the Revit API.

Snapshot DTO: Future element collection converts Revit elements into DTOs before rules execute.

Strategy: Rules, report writers, and fix providers will be replaceable implementations.

Repository: Settings, profiles, issue statuses, and scan history will be stored behind repositories.

Result object: Recoverable user/model states will return explicit results instead of throwing.

## Phase 0 Review Notes

- Revit API references are only in `BimQaQc.RevitAddin`.
- `Copy Local` is disabled for `RevitAPI.dll` and `RevitAPIUI.dll`.
- The first verification target is a clean restore, build, and test run.
- WPF, ExternalEvent, and actual Revit entry point classes are intentionally deferred to Phase 1 and Phase 2.
