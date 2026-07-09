# Design Patterns for Revit Add-ins

Use patterns to reduce coupling, not to decorate the code.

## Required Patterns by Situation

| Situation | Pattern | Why |
|---|---|---|
| Revit ribbon command | Command entry point | Keep `Execute` thin and predictable |
| Modeless WPF/WebView2 UI | Dispatcher plus ExternalEvent | Revit API must run in valid API context |
| WPF screens | MVVM | Keep UI state out of model services |
| Configurable rules, exporters, importers, or generators | Strategy | Add behavior without editing one giant switch |
| Parameter read/write | Adapter | Hide Revit storage types and lookup details |
| Report output | Writer/Strategy | CSV, HTML, PDF can vary independently |
| Settings/history | Repository | Keep storage replaceable |
| Revit element processing | Snapshot DTO | Avoid leaking `Element` into core logic |
| Operation errors | Result object | Avoid throwing for expected user/model states |
| Object creation | Factory | Centralize Revit-version or feature-specific construction |

## Thin External Command Pattern

```csharp
[Transaction(TransactionMode.Manual)]
public sealed class RunToolCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
    {
        var uiapp = commandData.Application;
        if (uiapp.ActiveUIDocument is null)
        {
            message = "Open a project before running this tool.";
            return Result.Cancelled;
        }

        return CompositionRoot
            .Create(uiapp)
            .RunTool()
            .ToRevitResult(ref message);
    }
}
```

## Snapshot Pattern

Convert Revit elements to lightweight DTOs before heavy processing:

```csharp
public sealed record ElementSnapshot(
    int ElementId,
    string UniqueId,
    string Category,
    string Name,
    IReadOnlyDictionary<string, string?> Parameters);
```

Rules consume `ElementSnapshot`, not `Autodesk.Revit.DB.Element`.

## Result Pattern

Use errors as data for recoverable states:

```csharp
public sealed record OperationResult(bool Success, string? Message)
{
    public static OperationResult Ok() => new(true, null);
    public static OperationResult Fail(string message) => new(false, message);
}
```

Throw exceptions only for unexpected programmer or infrastructure failures.
