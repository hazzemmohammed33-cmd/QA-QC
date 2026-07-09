# Phase 5 Revit Element Collection Safety And Data Contract

Feature: Collect Revit project elements into `ElementSnapshot` DTOs for the QA rule engine.
Primary user: BIM coordinator running a scan from the modeless BIM QA/QC Inspector window.
Command entry point: `RunScanRequest` executed by `RevitExternalEventHandler`.
Reads model? Yes.
Modifies model? No.
Runs from modeless UI? Yes, through ExternalEvent only.
Supports selection? Yes, through `ScanScope.CurrentSelection`.
Supports linked models? No in MVP; linked models are ignored and reported as unsupported for later phases.
Expected categories: `ScanOptions.SelectedCategories` or rule/profile category filters. Whole model falls back to model/documentation element instances.
Expected parameters: All instance parameters plus type-parameter fallback for rule-defined parameter names.

## Scenario Matrix

| Scenario | Example user action or model state | Failure mode | Required behavior |
|---|---|---|---|
| No active document | User opens UI with no project | Null reference | ExternalEvent guard rejects request before collection |
| Family document | User opens family editor | Invalid project assumptions | Reject with project-only message |
| Read-only/detached model | User runs scan in read-only model | Writes would fail | Allow read-only scan; no transactions |
| Empty current selection | Scope is `CurrentSelection` with nothing selected | Empty result or crash | Return empty snapshot list and completed response |
| Wrong category in selected categories | Category name does not map to Revit category | Filter cannot be built | Skip unknown category and report no matching elements |
| Deleted/null element | Element id resolves to null during collection | Null dereference | Skip null elements |
| Type id missing | Element has no valid type | Type fallback crash | Skip type fallback for invalid type id |
| Missing parameter | Parameter binding absent | Null reference | Return `null`, rule engine handles missing value |
| Duplicate display-name parameters | Localized/project parameters share name | Wrong value | Prefer first readable match, document display-name fallback risk |
| Wrong storage type | Value is integer/double/ElementId instead of string | Bad cast | Convert by `StorageType` with explicit handling |
| Huge model | 50k+ elements | UI freeze | Native filters, process batches of 500, progress callback, cancellation between batches |
| Linked element | User expects linked models scanned | Host collector misses linked data | MVP ignores linked models; future phase can add link processing |

## Data Contract

Feature: Revit model read into `ElementSnapshot`.
Data direction: Read/validate.
Model scope: Whole model, selected categories, or current selection.
Target categories: From `ScanOptions.SelectedCategories`; if empty, collect non-type instances using native Revit filters where possible.
Instance/type behavior: Instance parameters are read first. Type fallback is read only for profile rule parameter names absent from the instance dictionary.
Parameter identities: Built-in/GUID resolution is deferred; Phase 5 reads display names safely and records null for missing values.
External data source: Active Revit `Document` and optional `QaProfile`.
External data destination: In-memory `IReadOnlyList<ElementSnapshot>` and `ScanResult`.
Matching key: Revit `UniqueId` within model lineage.
Validation rules: None in RevitServices. Rule evaluation remains in Core.
Unit conversions: Strings are trimmed; integers and doubles use invariant strings; `ElementId` values become integer strings where possible.
Conflict behavior: Missing, unsupported, or unreadable parameters become `null`; collection continues.
Missing data behavior: Leave missing values as `null` in the snapshot dictionary.
Write permissions: No writes.
Preview required: No.
Rollback/undo behavior: No transaction.

## Required Guards

- Reuse ExternalEvent document guard before `RunScanRequest`.
- `RevitDocumentContext` rejects family documents.
- `ElementSnapshotCollector` never starts a transaction.
- `ParameterReader` handles null parameters and storage types.
- `ElementNavigator` resolves element ids at action time and reports stale elements.

## Batch Processing

Batch processing is mandatory for large model scans.

- Batch size is fixed at 500 elements for MVP.
- Progress is emitted after each batch.
- Cancellation is checked before each element and between batches.
- Partial data is not returned after cancellation; the request reports cancellation through the ExternalEvent boundary.

## Manual Verification Checklist

- Run scan with whole model in Revit 2024 sample project.
- Run scan with selected categories.
- Run scan with empty current selection.
- Cancel a large scan between batches.
- Confirm progress updates after each 500-element batch.
- Confirm no transaction appears in Revit Undo after scanning.
