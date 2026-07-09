# Phase 9 Scan History Contract

Feature: Scan History & Before/After Tracking

Data direction: sync/read

Model scope:
- Completed `ScanResult` records produced by the current Revit project.
- No live Revit element reads during comparison or persistence.

Target categories:
- All categories represented in `ScanResult.Issues`.

Instance/type behavior:
- Not applicable in Phase 9. Instance/type parameter reads already happened during scan collection.

Parameter identities:
- Not applicable for writes. Persisted issue status/notes are keyed by issue identity, not parameter binding.

External data source:
- Current in-memory `ScanResult`.
- Previous scan JSON files from local history.
- User-assigned issue statuses and notes from local JSON storage.

External data destination:
- `%AppData%\BimQaQc\History\{ProjectGUID}\`
- Scan files named `{ProjectName}_{Timestamp}.json`.
- Issue status file named `issue-status.json`.

Matching key: QaIssue.Fingerprint

Validation rules:
- Empty scan histories are valid.
- Missing or blank project GUID falls back to a stable local bucket.
- Missing issue fingerprint is ignored for before/after math and reported as unmatched.

Unit conversions:
- None.

Conflict behavior:
- Duplicate scan file names get a numeric suffix.
- Issue status saves overwrite the existing record for the same fingerprint.

Missing data behavior:
- No previous scan: comparison marks all current issues as new and hides previous/score trend messaging.
- Missing status record: issue remains in its scan-provided status.

Write permissions:
- File-system writes only. No Revit model writes.

Preview required: no

Rollback/undo behavior:
- Not applicable to the Revit model.

Architecture:
- Persistence uses the Repository Pattern in `BimQaQc.Infrastructure`.
- Before/after math stays in `BimQaQc.Core`.
- WPF ViewModels orchestrate scan completion, persistence, and display state.

Testing strategy:
- Core tests verify fixed/new/remaining/repeated/score-delta calculations.
- Infrastructure tests verify JSON storage path, file naming, latest scan loading, and status/note update semantics.
- Contract tests verify dashboard bindings and project identity payload fields.
