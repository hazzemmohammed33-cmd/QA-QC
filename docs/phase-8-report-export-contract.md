# Phase 8 Report Export Contract

Feature: Report Export

Data direction: export

Model scope:
- Current `ScanResult` produced by the QA/QC rule engine.
- No live Revit model reads during export.

Target categories:
- All issue categories present in the scan result.

Instance/type behavior:
- Export already-normalized issue metadata from `QaIssue`.
- Instance/type lookup happens earlier during scan collection.

Parameter identities:
- Exported parameter field is `QaIssue.ParameterName`.
- Display name is acceptable here because this is a report of detected issues, not a model write/sync operation.

External data source:
- `ScanResult`, `ModelHealthScore`, and `QaIssue` records in memory.

External data destination: CSV or self-contained HTML file

Matching key:
- `QaIssue.Fingerprint` when present.
- Fallback display keys: `UniqueId`, `ElementId`, `RuleId`.

Validation rules:
- Export requires a scan result with zero or more issues.
- Empty issue lists are valid and produce a report with headers and empty tables.
- File path is selected by the user through a save dialog.

Unit conversions:
- None in Phase 8. Values are already user-facing strings in `QaIssue`.

Conflict behavior:
- Existing file overwrite follows the Windows save dialog confirmation behavior.
- Missing optional values export as blank strings.

Missing data behavior:
- Missing project/file metadata is replaced with `Unknown`.
- Missing issue fields are exported as blank cells.

Write permissions:
- File-system write only. No Revit model write.

Preview required: no

Rollback/undo behavior:
- Not applicable. Export does not modify the Revit model.

Architecture:
- Report writers follow the Writer/Strategy Pattern.
- `CsvReportWriter` and `HtmlReportWriter` are pure Core strategies.
- WPF ViewModels choose the writer and file path; writers do not show dialogs.

Testing strategy:
- Unit tests verify CSV headers, row content, and special-character escaping.
- Unit tests verify HTML structure, score rendering, issue table content, and HTML encoding.
- Boundary checks verify Core does not reference Revit API.
