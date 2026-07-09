# Phase 6 Dashboard UI Contract

Feature: Scan Results Dashboard UI

User workflow:
- User opens the BIM QA/QC Inspector from the Revit ribbon.
- The first screen is a dense dashboard for scan controls, model health, severity counts, category breakdown, scan comparison, and recent critical issues.
- User chooses a QA profile and scan scope, runs a scan, watches progress, and sees results when the Revit ExternalEvent completes.

Revit entry point:
- `ShowQaPanelCommand` opens the modeless WPF window through `InspectorWindowHost`.
- `RunScanCommand` queues `RunScanRequest` through `RevitRequestDispatcher`.

UI surface: Modeless WPF dashboard view

UI layer:
- `MainWindow.xaml` owns the shell and hosts `DashboardView`.
- `DashboardView.xaml` owns the dashboard screen layout.
- `DashboardViewModel` owns scan state, profile/scope selection, progress, score cards, severity cards, category rows, and critical issue rows.
- Reusable controls: `ScoreCard`, `SeverityBadge`, `ProgressPanel`.

Revit API operations:
- None in the UI layer.
- Revit model access remains in `RunScanRequest` and `RevitServices`.

Core/domain services:
- `RuleEngine` produces `ScanResult`.
- `ModelHealthScore` supplies score-card values.
- `QaIssue` supplies severity summaries, category rows, and recent critical issue rows.

Data contracts/DTOs:
- Inputs: selected `QaProfile.Id`, selected `ScanScope`.
- Responses: `RevitRequestResponse` with `OperationProgress`, `OperationCompleted`, or `ActionFailed`.
- Completed scan payload must contain a `ScanResult` or an object with a `scanResult` property.

Persistence:
- None in Phase 6.

Transactions:
- None. Dashboard UI is read-only and only queues scan requests.

ExternalEvent needs: RunScanRequest through RevitRequestDispatcher

States: NoDocument, Ready, Scanning, Results, Error

Testing strategy:
- Contract tests verify the dashboard files, required bindings, controls, states, and shell routing.
- Build verifies WPF compilation.
- Boundary checks verify `BimQaQc.Core` remains free of Revit API references.

Known edge cases:
- Dispatcher unavailable outside Revit context: show `NoDocument`/error state and keep scan commands disabled.
- Progress payload missing percentage: preserve the message and keep the last known percentage.
- Completed payload shape differs: handle both direct `ScanResult` and anonymous wrapper payloads.
- Scan failed: show error state and preserve the latest message for the user.
