# Revit Add-in Project Structure

Use this structure for medium and large Revit add-ins. For a tiny one-command utility, keep the same boundaries but fewer projects.

```text
ProductName.sln

src/
  ProductName.RevitAddin/
    App.cs
    Commands/
      ShowPanelCommand.cs
      RunToolCommand.cs
    Ribbon/
      RibbonBuilder.cs
      Availability/
        ActiveDocumentAvailability.cs
    ExternalEvents/
      IRevitRequest.cs
      RevitRequestDispatcher.cs
      RevitExternalEventHandler.cs
    RevitServices/
      RevitDocumentContext.cs
      TransactionRunner.cs
      ElementCollectorService.cs
      ElementNavigator.cs
    UI/
      Wpf/
      WebView2/
    Resources/
      ProductName.addin

  ProductName.Core/
    Features/
      FeatureName/
        FeatureService.cs
        FeatureOptions.cs
        FeatureResult.cs
    Contracts/
    Validation/
    Rules/
    Scoring/

  ProductName.Infrastructure/
    Settings/
    Persistence/
    Reporting/
    Logging/

  ProductName.Web/
    package.json
    src/
      app/
      screens/
      components/
      native/

tests/
  ProductName.Core.Tests/
  ProductName.Infrastructure.Tests/
```

## Responsibilities

`ProductName.RevitAddin` references Revit API and adapts Revit concepts into your app. It should contain entry points, ribbon wiring, UI host, ExternalEvent bridge, and Revit-only services.

`ProductName.Core` must not reference Revit API. Put rules, validation, DTOs, algorithms, report models, scoring, and pure workflow logic here.

`ProductName.Infrastructure` handles files, settings, SQLite/JSON, report writing, telemetry/logging, and external APIs.

`ProductName.Web` exists only when the UI uses WebView2. Keep native messaging contracts explicit and versioned.

## File Naming Rules

- Use `*Command` only for Revit command entry points or UI command objects.
- Use `*Service` for use-case orchestration.
- Use `*Provider` for retrieving environment data.
- Use `*Repository` for persistence.
- Use `*Options` for input settings.
- Use `*Result` for operation outputs.
- Use `*Snapshot` for read-only Revit-derived DTOs.
- Use `*Request` for ExternalEvent requests.

## Boundary Test

For each class, answer:

```text
What does it do?
Who calls it?
What does it depend on?
Can it be tested without Revit?
Can its internals change without changing callers?
```

If a class has more than one strong answer to "what does it do?", split it.

