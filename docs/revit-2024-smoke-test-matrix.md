# Revit 2024 Smoke Test Matrix

The author has installed and run the add-in in Revit 2024. Use this matrix as a repeatable regression checklist when validating a new machine, Revit update, or representative project model.

| Test | Model | Expected Result |
|---|---|---|
| Revit 2024 starts with add-in | No model | No load errors |
| Ribbon tab appears | Project model | "BIM QA/QC" tab with "Open Inspector" button |
| No active document | No model | Command hidden/disabled or clear message |
| Family document blocked | Family file | Project-only tools cancel safely |
| Open Inspector | Project model | Modeless window appears |
| Run scan with General QA profile | small model (<100 elements) | Dashboard shows results and no crash |
| Run scan with General QA profile | medium model (1,000-5,000 elements) | Batching/progress remains responsive |
| Run scan with General QA profile | large model (10,000-50,000+ elements) | Batching/progress/cancel work without freezing |
| Click issue -> Select element | Project model with issues | Select element highlights element |
| Click issue -> Zoom to element | Project model with issues | Zoom to element changes active view |
| Stale/deleted element | Delete issue element before navigation | Clear stale element message, no crash |
| Missing parameter | Model with missing bindings | Missing parameter reported as issue/skipped fix |
| Read-only parameter | Read-only/system parameter issue | Auto-fix skips with user-facing message |
| Workshared owned element | Workshared model | Auto-fix skips or reports ownership |
| Export CSV report | Project model with results | File saved and opens correctly |
| Export HTML report | Project model with results | File saved and opens in browser |
| Apply auto-fix | Text parameter issue | Preview appears, value changes, one undo item |
| Close and reopen Inspector | Same project after scans | Previous scan history available |
| Disable add-in | Remove `.addin` file | Revit starts without BIM QA/QC add-in |

## Performance Notes

- small model: verify first scan and second scan comparison.
- medium model: verify batch progress labels and UI responsiveness.
- large model: verify cancellation between batches and no unbounded memory growth.
- workshared model: verify ownership failures produce skipped results instead of hard failures.
