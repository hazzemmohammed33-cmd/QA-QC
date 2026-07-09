# Phase 2 ExternalEvent Safety Matrix

Feature: ExternalEvent bridge for BIM QA/QC Inspector modeless WPF actions.
Primary user: BIM coordinator or Revit user running the inspector from the modeless WPF window.
Command entry point: `ShowQaPanelCommand` opens the window; WPF commands enqueue `IRevitRequest` objects.
Reads model? Yes, for current document checks, select, zoom, and future scan/export requests.
Modifies model? Only future `ApplyFixRequest`; Phase 2 creates a safe request boundary and rejects unavailable write behavior.
Runs from modeless UI? Yes.
Supports selection? Yes, for select and zoom by element id.
Supports linked models? Not in Phase 2; linked model writes are unsupported.
Expected categories: Any category for navigation; scan-specific filters start in later phases.
Expected parameters: None in Phase 2.

| User/model scenario | Likely failure | Guard or behavior | User message | Test/manual check |
|---|---|---|---|---|
| No active project document | Null reference from `ActiveUIDocument` | Handler checks active document before each request | Open a project before running this tool. | Trigger WPF command with no model |
| Family document active | Request assumes project document | Handler rejects unsupported document type | This tool works only in project documents. | Open a family file |
| Read-only document | Future writes would fail | Phase 2 request bridge exists; write request reports unavailable/blocked | Auto-fix is not available in this phase. | Open read-only model |
| Duplicate scan request queued | Long operation can overlap itself | Dispatcher blocks duplicate long-running request names while pending/running | RunScan is already running. | Click Run Scan twice |
| Selected element deleted after scan/list | `Document.GetElement` returns null | Select/zoom requests resolve `ElementId` at execution time and fail clearly | This element no longer exists in the model. | Delete element, then select from UI |
| Element id is invalid | `ElementId` cannot resolve | Request validates id and reports stale/invalid element | This element no longer exists in the model. | Queue `SelectElementRequest(-1)` |
| Modeless UI action | Revit API called from invalid context | ViewModel only enqueues dispatcher requests; handler executes in Revit API context | Request was queued for Revit. | Review command path |
| Request throws exception | Revit crash or swallowed error | Handler catches at request boundary, logs trace, reports failure | The request failed. See the log for details. | Throwing test/manual request |
| Huge model scan | UI freeze | Phase 2 only queues request; Phase 5 must batch and cancel | Scan engine is not available yet. | Manual smoke only |
| Transaction failure | Bad undo state | Phase 2 does not start write transactions; Phase 11 owns write workflow | Auto-fix is not available in this phase. | Confirm no transaction in Phase 2 request |

## Required Guards

- `RevitRequestGuards.RequireActiveProjectDocument(UIApplication)` validates `ActiveUIDocument`, project document, and non-null `Document`.
- Select and zoom resolve `Document.GetElement(new ElementId(id))` inside the request, not in the UI.
- Dispatcher rejects null requests and duplicate long-running request names.
- Handler catches exceptions once per request and reports structured `RevitRequestResponse`.

## Transaction And Worksharing Decisions

Phase 2 does not apply model writes. `ApplyFixRequest` is present as a safe stub so the message contract exists, but real validation, preview, worksharing checks, transactions, and undo grouping are deferred to Phase 11.

## Parameter Safety Decisions

Phase 2 does not read or write parameters. Parameter lookup, storage type checks, unit conversion, and missing binding behavior start in Phase 5 and Phase 11.

## Performance Risks

Long-running requests are marked by name and deduplicated while pending or running. Actual scan batching and cancellation are deferred to Phase 5, but the dispatcher contract is ready for progress and completion responses.

## User-Facing Failure Messages

- Open a project before running this tool.
- This tool works only in project documents.
- This element no longer exists in the model.
- RunScan is already running.
- Auto-fix is not available in this phase.
- The request failed. See the log for details.
