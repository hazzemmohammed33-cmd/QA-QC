# Phase 11 Safe Auto-Fix Contract

Feature: Safe Auto-Fix
Data direction: write
Operation type: Write
Preview: preview.requiredBeforeWrite = true
Undo group: TransactionGroup("BIM QA/QC Auto-Fix")
Workflow: Safe Write Workflow

## Data Contract

Feature: Safe Auto-Fix
Data direction: write
Model scope: selected issues from the current scan result
Target categories: categories represented by selected `QaIssue` records
Instance/type behavior: write instance parameters only in MVP; type parameter writes are skipped and reported
Parameter identities: issue `ParameterName` display-name fallback, with explicit null and duplicate handling
External data source: selected `QaIssue` records plus `FixPreview` confirmation payload
External data destination: current Revit project model
Matching key: `FixPreview.ElementId` resolved at execution time, with `UniqueId` carried for reporting
Validation rules: preview must include issue id, element id, parameter name, old value, new value, and non-empty new value
Unit conversions: string parameters only in MVP; numeric/double/unit writes are skipped and reported
Conflict behavior: skip missing element, missing parameter, read-only params, wrong storage type, worksharing ownership, and transaction failures
Missing data behavior: skip and include item-level message
Write permissions: project document only, not read-only, and checked inside Revit ExternalEvent
Preview required: yes
Rollback/undo behavior: one `TransactionGroup("BIM QA/QC Auto-Fix")`; each item uses a transaction and the group is assimilated only after item processing

## Scenario Matrix

| Scenario | Example user action or model state | Failure mode | Required behavior | User message | Test/manual check |
|---|---|---|---|---|---|
| No active document | User clicks Apply Auto-Fix from modeless UI with no project | Null document | Prevent before transaction | Open a project before applying fixes. | Start Revit without model |
| Family document | Active document is family editor | Wrong document type | Prevent before transaction | This tool works only in project documents. | Open family file |
| Read-only document | Detached/read-only project | Transaction rejected | Prevent before transaction | This document is read-only. | Open read-only model |
| No preview items | User clicks with no selected fixable issues | Empty write batch | Prevent | Select fixable issues before applying auto-fix. | Empty selection |
| Deleted element | Element removed after scan | `Document.GetElement` returns null | Skip item | Element no longer exists and was skipped. | Delete issue element before apply |
| Missing parameter | Category does not bind the parameter | Null parameter | Skip item | Parameter was not found. | Use wrong-category issue |
| Read-only params | System, type, group, or owned parameter | `Parameter.Set` would fail | Skip item | Parameter is read-only for this element. | Try read-only system parameter |
| Wrong storage type | Preview wants string but parameter is numeric/ElementId | Storage mismatch | Skip item | Only text parameters are supported by auto-fix in this MVP. | Numeric parameter |
| Worksharing ownership | Element owned by another user | Borrow failure or commit failure | Skip or fail item and report owner when available | Element is owned by another user and was skipped. | Workshared model |
| Transaction warning/failure | Revit commit returns non-committed status | Partial apply risk | Count failed item, continue next | Fix failed for this element. | Force invalid write |
| Partial failures | Mixed valid and invalid previews | All-or-nothing would hide successes | Continue item-by-item and report changed/skipped/failed | Auto-fix completed with partial results. | Mixed batch |

## Fix Type Matrix

| Fix type | Input | Preview behavior | Write behavior |
|---|---|---|---|
| TrimSpacesFixProvider | Text parameter with leading/trailing whitespace | New value is `Trim()` | Writes text if changed |
| CasingFixProvider | Text parameter and suggestion containing upper/lower/title case | Converts text casing | Writes text if changed |
| DefaultValueFixProvider | Empty text parameter | Uses configured default such as `PENDING_REVIEW` or `N/A` | Writes text if empty |

## Required Guards

- Run only through `RevitRequestDispatcher` and `ExternalEvent`.
- Require active project document and reject family/read-only documents.
- Resolve every `ElementId` at the last possible moment using `Document.GetElement`.
- Check parameter exists, `IsReadOnly`, and `StorageType.String` before `Parameter.Set`.
- Start transactions only after validation and preview confirmation.
- Report `successCount`, `skippedCount`, and `failedCount`.

## Manual Verification

- Confirm preview dialog appears before any model write.
- Confirm Revit Undo shows one logical auto-fix action.
- Confirm read-only params, deleted elements, wrong storage, and partial failures do not crash Revit.
