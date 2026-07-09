# Naming Contracts

Use this whenever an add-in creates, validates, imports, exports, or changes names for views, sheets, families, types, worksets, parameters, or generated files.

## Naming Table

| Object | Pattern | Regex | Valid examples | Collision behavior | Auto-change allowed |
|---|---|---|---|---|---|
| Sheets | `DISC-### - Name` | `^[A-Z]{1,3}-\d{3} - .+$` | `A-101 - Floor Plan` | Stop and report | No |
| Views | `DISC_LEVEL_VIEWTYPE` | `^[A-Z]{2,4}_L\d{2}_.+$` | `ARC_L02_FloorPlan` | Append suffix after preview | Yes |
| Export files | `{Project}_{Date}_{Discipline}` | `^[A-Za-z0-9_-]+$` | `Tower_2026-07-06_ARC` | Overwrite only after confirm | Yes |

## Required Decisions

- Is the pattern configurable?
- Which characters are forbidden?
- Are spaces allowed?
- Is casing normalized?
- How are duplicates handled?
- Does rename require preview?
- Does rename apply to selected items or whole model?

## Safe Rename Rules

- Generate the proposed name deterministically.
- Check duplicates before starting a transaction.
- Show old value and new value.
- Allow user to exclude rows before applying.
- Keep one logical undo group.

