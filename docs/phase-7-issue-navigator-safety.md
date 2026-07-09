# Phase 7 Issue Navigator Safety Contract

Feature: Issue Table & Navigator

User workflow:
- User runs a scan from the dashboard.
- User opens the Issues view, filters the issue table, selects an issue, reviews details, changes local status/notes, and queues Select or Zoom actions.
- Select and Zoom actions run through ExternalEvent requests and resolve the element in Revit at execution time.

Revit entry point:
- `ShowQaPanelCommand` opens the modeless WPF window.
- `SelectElementRequest` and `ZoomToElementRequest` are queued by `IssuesViewModel` through `RevitRequestDispatcher`.

UI surface: Modeless WPF issues view

UI layer:
- `IssuesView.xaml` owns the filter bar, issue table, batch toolbar, and split detail layout.
- `IssueDetailPanel.xaml` owns selected issue detail, local status, and note editing.
- `IssuesViewModel` owns filters, selected issue, local issue row state, and command routing.

Revit API operations:
- UI does not call Revit API directly.
- `ElementNavigator` resolves `ElementId` with `Document.GetElement` inside the ExternalEvent execution path.

Core/domain services:
- `ScanResult.Issues` supplies `QaIssue` data.
- `QaIssue` is wrapped by `QaIssueViewModel` for UI-only status, notes, and stale flags.

Data contracts/DTOs:
- Inputs: `QaIssue.ElementId`, `QaIssue.UniqueId`, `QaIssue.Status`, issue metadata fields.
- Requests: `SelectElementRequest`, `ZoomToElementRequest`.
- Responses: `RevitRequestResponse` with `OperationCompleted` or `ActionFailed`.

Persistence:
- None in Phase 7. Notes/status are UI-local until Phase 9 persistence.

Transactions:
- None. Select and Zoom are navigation actions and do not modify the model.

ExternalEvent needs:
- Select element by `ElementId`.
- Zoom to element by `ElementId`.
- Surface stale element failures back to the selected issue row.

States: Empty, Loaded, FilteredEmpty, StaleElement

## Scenario Matrix

| Scenario | Example user action or model state | Failure mode | Required behavior | User message | Test/manual check |
|---|---|---|---|---|---|
| Empty scan result | User opens Issues before scan or scan has no findings | Blank table ambiguity | Show Empty state and keep filters available | No issues found. Run a scan or adjust filters. | Open Issues before scan |
| Loaded issues | Scan returns findings | User needs scan-friendly list | Show table, select first issue, show detail panel | Issues loaded. | Run scan with fixture data |
| Filtered empty | User selects Severity=Error but only warnings exist | User thinks data disappeared | Show FilteredEmpty state with clear filters action | No issues match the current filters. | Apply restrictive filters |
| Deleted element | Element removed after scan/list is generated | `Document.GetElement` returns null | Resolve ElementId at the last possible moment, mark issue stale, keep row visible | This element no longer exists in the model. | Delete element after scan, then Select/Zoom |
| No active document | Modeless UI action after document close | Invalid Revit context | ExternalEvent guard fails and UI shows error | Open a project before running this tool. | Close model and click Select |
| Family document | User opens family editor | Unsupported navigation scope | Guard before request execution | This tool works only in project documents. | Try command in family document |
| Revit API exception | Selection or zoom throws | Navigation fails | Return `ActionFailed` and show user-facing message | Could not navigate to this element. | Manual smoke in Revit |

## Required Guards

- Modeless UI queues `SelectElementRequest` and `ZoomToElementRequest`; it never touches `Autodesk.Revit.*`.
- Navigation requests call `ElementNavigator`.
- `ElementNavigator` checks `UIDocument`, `Document`, invalid IDs, and `doc.GetElement(elementId)` null.
- Stale failures use exactly: `This element no longer exists in the model.`

## UI Verification Checklist

- Filter bar remains usable at 1000px width.
- Table columns use compact 11px text and avoid overlap with ellipsis.
- Zebra rows use `#F9FAFB`; hover rows use `#E6F4FA`.
- Detail panel does not cover Select/Zoom/Copy actions.
- Empty, loaded, filtered-empty, and stale element states are visible.
