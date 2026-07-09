---
name: revit-api-safety-edge-cases
description: Use when implementing, reviewing, or debugging Autodesk Revit API code that reads or modifies models, handles user selection, parameters, transactions, worksharing, linked models, modeless UI, or anything that could throw exceptions or crash Revit.
---

# Revit API Safety Edge Cases

## Overview

Treat every Revit add-in feature as a user-behavior and model-state problem before it is a coding problem. Enumerate how the user can misuse the tool, how the model can be in an unexpected state, and how the Revit API can reject the operation.

## Required Safety Workflow

1. Describe the command in one sentence.
2. Build a scenario matrix using [edge-case-scenario-template.md](references/edge-case-scenario-template.md).
3. Check model/API risks using [revit-api-risk-checklist.md](references/revit-api-risk-checklist.md).
4. Check parameters using [parameter-edge-cases.md](references/parameter-edge-cases.md) if the feature reads or writes parameters.
5. Check transactions and worksharing using [transaction-and-worksharing.md](references/transaction-and-worksharing.md) if the feature modifies the model.
6. Add guards, user messages, tests, or manual test cases for every high-risk scenario.

## Mandatory Questions

Ask these before writing Revit API code:

- What happens if no project is open?
- What happens if the active document is a family document?
- What happens if the model is read-only or detached?
- What happens if the user selects nothing?
- What happens if the user selects the wrong category?
- What happens if the selected element is deleted before the action runs?
- What happens if the element is pinned, grouped, in a design option, phased, or owned by another user?
- What happens if the parameter is missing, read-only, type-based, instance-based, or has the wrong storage type?
- What happens if the model is workshared and the user cannot borrow the element?
- What happens if the action is triggered from WPF/WebView2/modeless UI?
- What happens if the operation processes thousands of elements?
- What happens if a transaction commits with failures or warnings?

## Scenario Matrix Output

Every feature touching Revit API must produce a table like this:

| User/model scenario | Likely failure | Guard or behavior | User message | Test/manual check |
|---|---|---|---|---|
| User runs command with no active document | Null reference | Cancel before service call | Open a project before running this tool. | Start Revit with no model |
| User selects a linked element | Cannot modify linked doc | Skip or open read-only detail | This tool cannot modify linked model elements. | Select linked wall |
| Parameter is read-only | `Parameter.Set` fails | Check `IsReadOnly` | Parameter cannot be edited in this context. | Use system parameter |

If the matrix is missing, do not implement the feature yet.

## Guardrail Patterns

Use explicit guard methods:

```csharp
public static OperationResult<Document> RequireProjectDocument(UIApplication uiapp)
{
    var uidoc = uiapp.ActiveUIDocument;
    if (uidoc is null)
        return OperationResult<Document>.Fail("Open a project before running this tool.");

    var doc = uidoc.Document;
    if (doc.IsFamilyDocument)
        return OperationResult<Document>.Fail("This tool works only in project documents.");

    if (doc.IsReadOnly)
        return OperationResult<Document>.Fail("This document is read-only.");

    return OperationResult<Document>.Ok(doc);
}
```

## Red Flags

- Revit API called directly from WPF, WebView2, timer, background thread, or async continuation.
- `LookupParameter` used without checking duplicates, localization, or null.
- `Parameter.Set` called without checking `IsReadOnly` and `StorageType`.
- A transaction starts before validation.
- Element IDs are persisted as the only identity across sessions.
- Full-model processing uses LINQ before native Revit filters.
- Code catches all exceptions and returns success.
- Add-in modifies elements in linked models without explicit link handling.

## Required Output

When this skill is used, return:

1. Scenario matrix.
2. Required guards.
3. Transaction and worksharing decisions.
4. Parameter safety decisions.
5. Performance risks.
6. User-facing failure messages.
7. Tests or manual verification checklist.

## Common Mistakes

| Mistake | Safer behavior |
|---|---|
| Assume active document exists | Guard `ActiveUIDocument` |
| Assume selected element still exists | Resolve `Document.GetElement` at action time |
| Assume parameter exists | Validate parameter and produce clear message |
| Assume project units | Use Revit unit APIs and explicit conversions |
| Modify during read-only processing | Separate read-only collection from explicit write action |
| Ignore worksharing | Check checkout/ownership before write |
| Run from modeless UI directly | Queue request and raise `ExternalEvent` |
