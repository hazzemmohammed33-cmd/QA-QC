# Edge Case Scenario Template

Use this template for every Revit API feature.

```text
Feature:
Primary user:
Command entry point:
Reads model? yes/no
Modifies model? yes/no
Runs from modeless UI? yes/no
Supports selection? yes/no
Supports linked models? yes/no
Expected categories:
Expected parameters:
```

## Scenario Matrix

| Scenario | Example user action or model state | Failure mode | Required behavior |
|---|---|---|---|
| No active document | User opens Revit but no model | Null reference | Cancel with message |
| Wrong document type | User opens family editor | Invalid API assumption | Disable command or cancel |
| Empty selection | User clicks tool without selecting | Empty result or crash | Prompt/select workflow |
| Wrong category | User selects wall for door-only tool | Invalid cast | Skip with warning |
| Deleted element | Element removed after UI list or cached data is generated | `GetElement` returns null | Mark stale and refresh |
| Linked element | User selects linked model object | Cannot edit host doc | Read-only or unsupported message |
| Read-only parameter | System/type/group parameter | `Set` fails | Skip and explain |
| Workshared ownership | Element owned by someone else | Borrow failure | Skip and list owner when available |
| Grouped element | Element in group | Modification may fail | Warn or require ungroup/edit group |
| Pinned element | Pinned model element | Modification may be blocked | Ask before unpinning or skip |
| Design option | Element not in main option | Wrong scope | Respect active option or show filter |
| Huge model | 100k elements | Freeze/performance | Native filters, batches, cancel |
| Transaction failure | Revit posts warnings/errors | Commit rolls back/pending | Failure handling and result reporting |

## Acceptance Rule

For each high-risk row, define one of:

- Prevent: disable or cancel before operation.
- Skip: continue with other elements and report skipped item.
- Confirm: show preview and require user approval.
- Recover: refresh stale data and retry once.
- Fail clearly: stop with a user-facing message.
