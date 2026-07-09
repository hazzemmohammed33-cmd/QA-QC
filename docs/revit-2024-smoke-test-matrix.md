# Revit 2024 Smoke Test Matrix

Use Release build output installed through `installer/BimQaQcInstaller.ps1`. Record actual results before internal pilot approval.

| Test | Model | Expected Result | Actual Result | Pass |
|---|---|---|---|---|
| Revit 2024 starts with add-in | No model | No load errors | Not executed in this environment | No |
| Ribbon tab appears | Project model | "BIM QA/QC" tab with "Open Inspector" button | Not executed in this environment | No |
| No active document | No model | Command hidden/disabled or clear message | Not executed in this environment | No |
| Family document blocked | Family file | Project-only tools cancel safely | Not executed in this environment | No |
| Open Inspector | Project model | Modeless window appears | Not executed in this environment | No |
| Run scan with General QA profile | small model (<100 elements) | Dashboard shows results and no crash | Not executed in this environment | No |
| Run scan with General QA profile | medium model (1,000-5,000 elements) | Batching/progress remains responsive | Not executed in this environment | No |
| Run scan with General QA profile | large model (10,000-50,000+ elements) | Batching/progress/cancel work without freezing | Not executed in this environment | No |
| Click issue -> Select element | Project model with issues | Select element highlights element | Not executed in this environment | No |
| Click issue -> Zoom to element | Project model with issues | Zoom to element changes active view | Not executed in this environment | No |
| Stale/deleted element | Delete issue element before navigation | Clear stale element message, no crash | Not executed in this environment | No |
| Missing parameter | Model with missing bindings | Missing parameter reported as issue/skipped fix | Not executed in this environment | No |
| Read-only parameter | Read-only/system parameter issue | Auto-fix skips with user-facing message | Not executed in this environment | No |
| Workshared owned element | Workshared model | Auto-fix skips or reports ownership | Not executed in this environment | No |
| Export CSV report | Project model with results | File saved and opens correctly | Not executed in this environment | No |
| Export HTML report | Project model with results | File saved and opens in browser | Not executed in this environment | No |
| Apply auto-fix | Text parameter issue | Preview appears, value changes, one undo item | Not executed in this environment | No |
| Close and reopen Inspector | Same project after scans | Previous scan history available | Not executed in this environment | No |
| Disable add-in | Remove `.addin` file | Revit starts without BIM QA/QC add-in | Not executed in this environment | No |

## Performance Notes

- small model: verify first scan and second scan comparison.
- medium model: verify batch progress labels and UI responsiveness.
- large model: verify cancellation between batches and no unbounded memory growth.
- workshared model: verify ownership failures produce skipped results instead of hard failures.
