---
name: revit-addin-data-parameters
description: Use when a Revit add-in reads, writes, validates, imports, exports, maps, or synchronizes BIM model data, including parameters, shared parameters, naming conventions, schedules, element metadata, data contracts, Excel/JSON/CSV exchange, or rule-driven transformations.
---

# Revit Add-in Data Parameters

## Overview

Make model data explicit before coding. Any add-in that touches Revit parameters, names, metadata, schedules, imports, exports, or transformations needs a data contract that defines scope, identity, conversion, validation, and failure behavior.

## Required Workflow

1. Identify the data workflow: read, write, validate, rename, import, export, map, synchronize, generate, or report.
2. Define scope: categories, element types, instances, views, sheets, rooms, spaces, families, links, worksets, or current selection.
3. Define parameter identity and binding rules using [parameter-contracts.md](references/parameter-contracts.md).
4. Define naming rules using [naming-contracts.md](references/naming-contracts.md) when the add-in creates or changes names.
5. Define operation config using [data-operation-schema.md](references/data-operation-schema.md).
6. Send write operations and risky reads through `revit-api-safety-edge-cases`.

## Data Contract

Before implementing, produce this:

```text
Feature:
Data direction: read/write/import/export/sync
Model scope:
Target categories:
Instance/type behavior:
Parameter identities:
External data source:
External data destination:
Matching key:
Validation rules:
Unit conversions:
Conflict behavior:
Missing data behavior:
Write permissions:
Preview required: yes/no
Rollback/undo behavior:
```

If there is no clear matching key, do not implement import/sync yet.

## Parameter Identity Rules

- Prefer built-in parameter IDs or shared parameter GUIDs over display names.
- Use display names only when the workflow explicitly accepts localization and duplicates risk.
- Decide instance vs type lookup before coding.
- Define whether type fallback is allowed.
- Define whether missing bindings should be created, reported, or ignored.
- Define whether values are user-entered, generated, imported, or derived.

## Data Operation Types

| Operation | Required extra decisions |
|---|---|
| Read/export | fields, filters, output format, stale element behavior |
| Write/update | preview, transaction, read-only parameters, ownership |
| Rename | uniqueness, regex, collision handling, preview |
| Import/sync | matching key, conflict resolution, missing rows/elements |
| Generate | deterministic naming, duplicate prevention, undo grouping |
| Validate | severity, message, suggested user action |

## Required Outputs

When this skill is used, return:

1. Data contract.
2. Parameter table.
3. Naming contract if names are touched.
4. Import/export mapping if external files are involved.
5. Validation and conflict rules.
6. Revit API edge cases to test.
7. Suggested DTOs and service boundaries.

## Common Mistakes

| Mistake | Fix |
|---|---|
| Using `LookupParameter` everywhere | Prefer built-in IDs/GUIDs; document fallback |
| Mixing instance/type values accidentally | Define lookup order explicitly |
| Writing values without preview | Preview changed values for user confirmation |
| Importing rows without stable keys | Define matching key first |
| Hard-coding company naming | Put naming rules in config |
| Ignoring units | Define internal/display unit conversion |
| Treating missing data as exception | Make missing behavior explicit |

## Assets

- Use [parameter-contract-template.json](assets/parameter-contract-template.json) for parameter-heavy tools.
- Use [data-operation-template.json](assets/data-operation-template.json) for import/export/sync tools.

