# Manual Test Matrix

Use this matrix for every Revit add-in release.

| Test | Revit version | Model | Expected result | Actual result | Pass |
|---|---|---|---|---|---|
| Startup | 2025 | No model | Revit starts without load error |  |  |
| Ribbon | 2025 | Project model | Button appears in correct panel |  |  |
| No document | 2025 | No model | Command disabled or shows clear message |  |  |
| Family doc | 2025 | Family file | Unsupported tools disabled or cancel safely |  |  |
| Main workflow | 2025 | Sample project | Primary feature succeeds |  |  |
| Empty selection | 2025 | Sample project | Clear message, no crash |  |  |
| Wrong category | 2025 | Sample project | Skips or warns |  |  |
| Missing parameter | 2025 | Sample project | Reports missing parameter |  |  |
| Read-only parameter | 2025 | Sample project | Skips with message |  |  |
| Workshared owned element | 2025 | Workshared model | Skips or reports ownership |  |  |
| Undo | 2025 | Sample project | One sensible undo item |  |  |
| Logs | 2025 | Any | Error log contains operation context |  |  |

## Notes

- Repeat rows for every supported Revit major version.
- Use Release build output.
- Test the installed path, not only Visual Studio debug path.
- Record failures with exact user action and model state.

