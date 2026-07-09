---
name: revit-addin-architecture
description: Use when designing, scaffolding, refactoring, or reviewing Autodesk Revit add-ins that need maintainable C# architecture, clean layering, team-readable code, services, commands, MVVM, WebView2, or testable backend logic.
---

# Revit Add-in Architecture

## Overview

Design every Revit add-in as a small product with boundaries, not as code hidden inside `IExternalCommand.Execute`. Keep Revit API access thin and isolated; keep domain logic testable without Revit.

## Required Workflow

1. Identify the feature type: command-only, modeless UI, dockable pane, automation, model processor, parameter tool, exporter, importer, generator, or data sync.
2. Write an architecture contract before implementation: entry points, UI layer, Revit API layer, core services, persistence, and tests.
3. Choose design patterns deliberately from [design-patterns.md](references/design-patterns.md).
4. Map files using [project-structure.md](references/project-structure.md).
5. Review the design with [code-review-checklist.md](references/code-review-checklist.md).
6. Only then write implementation tasks or code.

## Architecture Contract

Before coding, produce this contract:

```text
Feature:
User workflow:
Revit entry point:
UI surface:
Revit API operations:
Core/domain services:
Data contracts/DTOs:
Persistence:
Transactions:
ExternalEvent needs:
Testing strategy:
Known edge cases:
```

If any field is unknown, make a conservative assumption and state it.

## Layering Rules

| Layer | Owns | Must Not Do |
|---|---|---|
| Addin | `IExternalApplication`, ribbon, `IExternalCommand`, registration | Business logic |
| UI | WPF views, ViewModels, WebView2 host | Direct Revit API calls |
| RevitServices | `Document`, `UIApplication`, collectors, transactions | UI state management |
| Core | rules, calculations, validation, DTOs | Reference `Autodesk.Revit.*` |
| Infrastructure | files, settings, SQLite/JSON, logging | Own feature decisions |
| Tests | unit tests, fake snapshots, contract tests | Require Revit unless explicitly integration tests |

## Non-Negotiable Patterns

- Keep `IExternalCommand.Execute` as an entry point that validates context and delegates.
- Put Revit model access behind services such as `IElementCollector`, `IParameterWriter`, or `ITransactionRunner`.
- Convert Revit elements to DTOs before running rule-heavy logic.
- Use `Result<T>` or explicit error objects for recoverable errors.
- Use dependency injection at composition boundaries, even if the container is simple manual wiring.
- Name services by business action: `ScanModelService`, `ApplyFixService`, `ExportReportService`.
- Keep transactions close to the model-modifying Revit service, not in the UI.
- Prefer small files with one responsibility over large "manager" classes.

## Output Shape

When this skill is used, return:

1. Recommended architecture approach.
2. Folder/file structure.
3. Main interfaces and data contracts.
4. Design patterns used and why.
5. Risks and edge cases to hand to `revit-api-safety-edge-cases`.
6. Test strategy.

## Common Mistakes

| Mistake | Fix |
|---|---|
| All logic in `ExternalCommand` | Move logic to application/core services |
| Passing `Element` everywhere | Use `ElementId`, `UniqueId`, or DTO snapshots |
| UI directly edits model | Use command/service plus transaction runner |
| Modeless UI touches Revit API | Use `ExternalEvent` |
| Business rules depend on Revit DLLs | Move rules to `Core` and feed DTOs |
| One giant service | Split by use case and persistence boundary |

## References

- Use [project-structure.md](references/project-structure.md) when creating or restructuring a solution.
- Use [design-patterns.md](references/design-patterns.md) when deciding MVVM, command, strategy, repository, adapter, DTO, factory, or result patterns.
- Use [code-review-checklist.md](references/code-review-checklist.md) before considering architecture complete.
