# Revit Add-in Architecture Review Checklist

Use this before implementation and before merging.

## Entry Points

- `IExternalCommand.Execute` validates context and delegates.
- `IExternalApplication.OnStartup` only registers ribbon, panes, events, and shared services.
- Commands return clear `Result.Succeeded`, `Result.Cancelled`, or `Result.Failed` with user-facing messages.
- Availability classes hide commands when no valid document exists.

## Revit API Boundaries

- Core/domain projects do not reference `RevitAPI.dll` or `RevitAPIUI.dll`.
- Revit API objects do not leak into WebView2 payloads, persistence, or tests.
- Long model operations use native filters before LINQ.
- Model modifications are wrapped in named transactions.

## Team Readability

- Folder structure matches feature boundaries.
- Class names describe business actions.
- Public methods have small parameter lists or options objects.
- Error messages explain user action, not internal implementation.
- No "Manager", "Helper", or "Utils" class unless the scope is genuinely narrow.

## Testability

- Core rules and calculations can be unit-tested without Revit.
- Revit services are small enough to smoke-test manually.
- DTO contracts are versioned when WebView2 or external files depend on them.
- Edge cases from `revit-api-safety-edge-cases` are represented in tests or manual verification.

## Maintainability

- Adding a new rule/exporter/screen should not require editing unrelated code.
- UI state and Revit transaction state are separate.
- Logging captures operation name, Revit version, document title, and error details.
- Build output separates Revit versions when APIs or target frameworks differ.
