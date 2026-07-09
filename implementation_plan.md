# BIM QA/QC Revit 2024 Add-in — Implementation Plan

> **Target:** Autodesk Revit 2024 (Version 24) · .NET Framework 4.8 · WPF + WebView2 UI  
> **Product Name:** BIM QA/QC Inspector  
> **Source Spec:** [2026-07-06-bim-qa-qc-revit-plugin.md](file:///c:/Users/Hazem/Desktop/2026-07-06-bim-qa-qc-revit-plugin.md)  
> **UI Design:** Stitch MCP project *"BIM QA/QC Inspector Interface"* (4 screens)  
> **Skills Directory:** [d:\QA-Revit2024 plugin](file:///d:/QA-Revit2024%20plugin)

---

## User Review Required

> [!IMPORTANT]
> **Revit Version Override.** The spec targets Revit 2025/2026 (.NET 8) first. You have stated Revit **2024** (Version 24). This plan is written **entirely for Revit 2024 / .NET Framework 4.8**. All project files, SDK references, target frameworks, and WebView2 package versions will be selected for .NET Framework 4.8. Please confirm this is correct.

> [!IMPORTANT]
> **No React/TypeScript/Vite.** Since we are targeting .NET Framework 4.8 on Revit 2024, and you specified "WPF Framework" for the UI, this plan uses a **pure WPF** approach for the UI layer — no WebView2, no React, no Vite, no TypeScript. The Stitch UI design screens will be **faithfully replicated in WPF/XAML** using the same design system (colors, typography, spacing, components). This avoids WebView2 runtime dependency issues on older Revit 2024 machines and keeps the stack simpler. **If you still want WebView2 + React inside the WPF shell**, please let me know and I will revise this plan accordingly.

> [!WARNING]
> **No Code Will Be Written.** Per your instruction, this document is the plan only. Implementation begins only after your explicit approval.

---

## Open Questions

> [!IMPORTANT]
> **Q1 — UI Surface: Modeless Window vs. Dockable Pane?**  
> The spec mentions both. Dockable panes are more integrated but have stricter lifecycle rules in Revit 2024. A modeless `Window` is simpler to implement and debug. **Recommendation:** Start with a modeless WPF window for MVP; migrate to a dockable pane in a hardening phase. Do you agree, or do you want a dockable pane from the start?

> [!IMPORTANT]
> **Q2 — Persistence: JSON or SQLite?**  
> The spec recommends SQLite for scan history and JSON for profiles/settings. For Revit 2024 (.NET Framework 4.8), shipping SQLite requires bundling `System.Data.SQLite` or `Microsoft.Data.Sqlite`. **Recommendation:** Use JSON files for everything in the MVP, then add SQLite in Phase 9 (Scan History). Do you agree?

> [!IMPORTANT]
> **Q3 — Confirm WPF-Only (No WebView2)?**  
> The Stitch UI designs can be faithfully replicated in pure WPF/XAML. This keeps the deployment simpler (no WebView2 Runtime prerequisite). However, if you prefer WebView2 for future flexibility, the architecture will be WPF host + WebView2 control + embedded HTML/JS. Please confirm your preference.

---

## UI Design Reference (Stitch MCP)

The following 4 screens from the **"BIM QA/QC Inspector Interface"** Stitch project define the visual target:

````carousel
![Dashboard - BIM QA/QC Inspector](C:/Users/Hazem/.gemini/antigravity-ide/brain/3fca13f1-7a9f-495e-b77f-0e620c7e3134/dashboard_screen.png)
<!-- slide -->
![Run Scan - BIM QA/QC Inspector](C:/Users/Hazem/.gemini/antigravity-ide/brain/3fca13f1-7a9f-495e-b77f-0e620c7e3134/run_scan_screen.png)
<!-- slide -->
![Issues - BIM QA/QC Inspector](C:/Users/Hazem/.gemini/antigravity-ide/brain/3fca13f1-7a9f-495e-b77f-0e620c7e3134/issues_screen.png)
<!-- slide -->
![Rule Builder - BIM QA/QC Inspector](C:/Users/Hazem/.gemini/antigravity-ide/brain/3fca13f1-7a9f-495e-b77f-0e620c7e3134/rule_builder_screen.png)
````

### Design System Tokens (from Stitch)

| Token | Value |
|---|---|
| Primary | `#0696D7` (Autodesk Blue) |
| Primary Container | `#007CB3` |
| Surface | `#F6FAFF` |
| On Surface | `#171C20` |
| On Surface Variant | `#3F4850` |
| Error | `#BA1A1A` |
| Warning (Tertiary) | `#894D00` / `#AD6200` |
| Outline | `#6F7881` |
| Outline Variant | `#BEC8D1` |
| Surface Container | `#EAEEF4` |
| Font | Inter (all weights) |
| Display | 18px / 600 / 24px line-height |
| Header Section | 14px / 600 / 20px |
| Body MD | 13px / 400 / 18px |
| Body SM | 12px / 400 / 16px |
| Table Data | 11px / 400 / 14px |
| Label Caps | 10px / 700 / 12px / 0.05em tracking |
| Corner Radius | 4px (0.25rem) |
| Spacing Base | 4px |
| Spacing SM/MD/LG/XL | 8px / 12px / 16px / 24px |

---

## Skill-to-Phase Mapping

The 5 development skills are mapped to the phases where the executing LLM **must** apply them. The mapping is both **primary** (the skill is the dominant concern) and **supporting** (the skill contributes guards, contracts, or checklists).

| Skill | Primary Phases | Supporting Phases |
|---|---|---|
| **S1: revit-addin-architecture** | Phase 0, Phase 1, Phase 2 | All phases (layering review) |
| **S2: revit-api-safety-edge-cases** | Phase 2, Phase 5, Phase 11 | Phase 7, Phase 12 |
| **S3: revit-addin-data-parameters** | Phase 3, Phase 4, Phase 5 | Phase 8, Phase 10, Phase 11 |
| **S4: revit-wpf-webview2-ui** | Phase 1, Phase 6, Phase 7 | Phase 10, Phase 12 |
| **S5: revit-addin-testing-release** | Phase 12 | Phase 4 (unit tests), Phase 8 (report tests) |

---

## Proposed Changes

### Solution Structure

The solution follows the layered architecture mandated by **S1: revit-addin-architecture** → [project-structure.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/project-structure.md).

```text
BimQaQc.sln                             (.NET Framework 4.8)

src/
  BimQaQc.RevitAddin/                   (Class Library → Revit add-in DLL)
    BimQaQc.RevitAddin.csproj           [.NET Framework 4.8, refs RevitAPI 2024]
    App.cs                              (IExternalApplication)
    Commands/
      ShowQaPanelCommand.cs             (IExternalCommand)
    Ribbon/
      RibbonBuilder.cs
      Availability/
        ProjectDocumentAvailability.cs  (IExternalCommandAvailability)
    ExternalEvents/
      IRevitRequest.cs
      RevitRequestDispatcher.cs
      RevitExternalEventHandler.cs
      Requests/
        RunScanRequest.cs
        SelectElementRequest.cs
        ZoomToElementRequest.cs
        ApplyFixRequest.cs
        ExportReportRequest.cs
    RevitServices/
      RevitDocumentContext.cs
      ElementSnapshotCollector.cs
      ParameterReader.cs
      ElementNavigator.cs
      TransactionRunner.cs
    UI/
      MainWindow.xaml / .xaml.cs         (Modeless WPF window — host shell)
      ViewModels/
        MainViewModel.cs
        DashboardViewModel.cs
        IssuesViewModel.cs
        ScanViewModel.cs
        RuleBuilderViewModel.cs
        SettingsViewModel.cs
      Views/
        DashboardView.xaml
        RunScanView.xaml
        IssuesView.xaml
        RuleBuilderView.xaml
        SettingsView.xaml
      Controls/
        SeverityBadge.xaml
        ScoreCard.xaml
        ProgressPanel.xaml
        FilterBar.xaml
        IssueDetailPanel.xaml
        FixPreviewDialog.xaml
      Converters/
        SeverityToColorConverter.cs
        StatusToIconConverter.cs
        ScoreToColorConverter.cs
      Styles/
        DesignSystem.xaml              (ResourceDictionary — all Stitch tokens)
        ButtonStyles.xaml
        TableStyles.xaml
        BadgeStyles.xaml
    Resources/
      BimQaQc.addin                    (Manifest for Revit 2024)
      Icons/

  BimQaQc.Core/                         (Class Library — NO Revit refs)
    BimQaQc.Core.csproj                 [.NET Framework 4.8]
    Profiles/
      QaProfile.cs
      RuleDefinition.cs
      RuleOperator.cs
      ScoreWeights.cs
      ProfileLoader.cs
      ProfileValidator.cs
    Rules/
      IRule.cs
      RuleEngine.cs
      RequiredParameterRule.cs
      NamingConventionRule.cs
      AllowedValuesRule.cs
      NumericRangeRule.cs
      RegexRule.cs
      RuleFactory.cs
    Issues/
      QaIssue.cs
      IssueSeverity.cs
      IssueStatus.cs
      IssueFingerprint.cs
      IssueDiscipline.cs
    Scanning/
      ScanOptions.cs
      ScanResult.cs
      ScanScope.cs
      ElementSnapshot.cs
    Scoring/
      ModelHealthScore.cs
      CategoryScore.cs
      ScoreCalculator.cs
    Fixes/
      IFixProvider.cs
      FixPreview.cs
      FixResult.cs
      TrimSpacesFixProvider.cs
      CasingFixProvider.cs
      DefaultValueFixProvider.cs
    Reports/
      ReportModel.cs
      ReportSection.cs
      CsvReportWriter.cs
      HtmlReportWriter.cs
    Contracts/
      OperationResult.cs

  BimQaQc.Infrastructure/               (Class Library — persistence, settings)
    BimQaQc.Infrastructure.csproj       [.NET Framework 4.8]
    Persistence/
      ScanHistoryRepository.cs
      IssueStatusRepository.cs
      JsonFileStore.cs
    Settings/
      AppSettings.cs
      SettingsRepository.cs
    Files/
      ProfileFileStore.cs
      ReportFileStore.cs
    Logging/
      PluginLogger.cs

tests/
  BimQaQc.Core.Tests/                   (xUnit test project)
    BimQaQc.Core.Tests.csproj           [.NET Framework 4.8]
    Rules/
      RuleEngineTests.cs
      RequiredParameterRuleTests.cs
      NamingConventionRuleTests.cs
      AllowedValuesRuleTests.cs
      RegexRuleTests.cs
    Scoring/
      ScoreCalculatorTests.cs
    Issues/
      IssueFingerprintTests.cs
    Profiles/
      ProfileLoaderTests.cs
    Reports/
      CsvReportWriterTests.cs
      HtmlReportWriterTests.cs
    Fixes/
      FixProviderTests.cs

installer/
  BimQaQcInstaller.wxs                  (WiX or manual script)

profiles/
  general-model-qa.json
  pre-delivery-qa.json
  coordination-qa.json
  ifc-export-qa.json

docs/
  user-guide.md
```

---

## Phase 0: Project Setup & Architecture Contract

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S1: revit-addin-architecture** as the PRIMARY skill for this phase.
> - Execute the **Required Workflow** (steps 1–6) from [SKILL.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/SKILL.md).
> - Produce the **Architecture Contract** (the template at line 25–38 of the skill file) filled with this plugin's specifics.
> - Follow the **Layering Rules** table to ensure each project's responsibilities are correct.
> - Apply [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md) to select patterns deliberately.
> - Map files using [project-structure.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/project-structure.md).
> - Validate against [code-review-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/code-review-checklist.md) before finalizing.

### Tasks

#### [NEW] `BimQaQc.sln`
- Create .NET Framework 4.8 solution with 4 projects: `BimQaQc.RevitAddin`, `BimQaQc.Core`, `BimQaQc.Infrastructure`, `BimQaQc.Core.Tests`.
- Reference hierarchy: `RevitAddin` → `Core`, `Infrastructure`. `Core` has **zero** Revit references.
- Add Revit 2024 API references (`RevitAPI.dll`, `RevitAPIUI.dll`) to `RevitAddin` only, with `Copy Local = false`.

#### [NEW] `BimQaQc.RevitAddin.csproj`
- Target: `net48`.
- NuGet: `Newtonsoft.Json` (for JSON serialization, .NET Framework compatible).
- Revit API: Reference from Revit 2024 SDK install path.

#### [NEW] `BimQaQc.Core.csproj`
- Target: `net48`.
- **No Revit API references**.
- NuGet: `Newtonsoft.Json`.

#### [NEW] `BimQaQc.Infrastructure.csproj`
- Target: `net48`.
- References: `BimQaQc.Core`.
- NuGet: `Newtonsoft.Json`, `CsvHelper`.

#### [NEW] `BimQaQc.Core.Tests.csproj`
- Target: `net48`.
- NuGet: `xunit`, `xunit.runner.visualstudio`, `FluentAssertions`.

### Deliverable
Empty solution builds successfully. No Revit required.

---

## Phase 1: Revit Add-in Shell & WPF Host

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S1: revit-addin-architecture** — Use the **Thin External Command Pattern** from [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md). `IExternalCommand.Execute` must validate context and delegate.
>
> **Apply S4: revit-wpf-webview2-ui** as the PRIMARY skill for UI setup.
> - Execute the **Required Workflow** (steps 1–6) from [SKILL.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/SKILL.md).
> - Decide UI surface: **Modeless WPF window** (recommended for MVP).
> - Implement **MVVM pattern**: code-behind limited to initialization; all UI state in ViewModels.
> - Follow the **MVVM Rules** (keep code-behind minimal, state in ViewModels, commands for user actions).
> - Follow the file structure from [mvvm-webview2-bridge.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/references/mvvm-webview2-bridge.md).
> - Design all **Required States** (no active document, scan running, error, cancellation, stale data).
> - Review with [ui-quality-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/references/ui-quality-checklist.md).

### Tasks

#### [NEW] `App.cs` (IExternalApplication)
- `OnStartup`: Register ribbon panel with `RibbonBuilder`. Register `ExternalEvent`.
- `OnShutdown`: Clean up resources, close modeless window if open.

#### [NEW] `RibbonBuilder.cs`
- Create a Revit ribbon tab: **"BIM QA/QC"**.
- Create a panel: **"Inspector"**.
- Add a push button: **"Open Inspector"** → `ShowQaPanelCommand`.
- Set button icon (32×32 and 16×16 PNG).
- Set `AvailabilityClassName` to `ProjectDocumentAvailability`.

#### [NEW] `ProjectDocumentAvailability.cs`
- Implement `IExternalCommandAvailability`.
- Return `true` only when `ActiveUIDocument` is not null, document is a project (not family), and document is not read-only.

#### [NEW] `ShowQaPanelCommand.cs`
- Implement `IExternalCommand`.
- Validate context (per S1 Thin Command Pattern).
- Create and show `MainWindow` as a modeless WPF window (owned by Revit's main window).
- If already open, bring to front.

#### [NEW] `MainWindow.xaml`
- WPF modeless window.
- Left sidebar with icon buttons (matching Stitch design): Dashboard, Run Scan, Issues, Rule Builder, Settings.
- `ContentControl` for active view switching.
- Apply `DesignSystem.xaml` ResourceDictionary with all Stitch design tokens.
- Window size: 1280×900, min 1000×700.

#### [NEW] `DesignSystem.xaml`
- Complete ResourceDictionary implementing every Stitch design token.
- `SolidColorBrush` resources for all named colors.
- `Style` resources for all typography tiers (Display, HeaderSection, BodyMd, BodySm, TableData, LabelCaps).
- Corner radius, spacing, and component styles (buttons, badges, inputs, table rows).

#### [NEW] `BimQaQc.addin`
- `.addin` manifest targeting Revit 2024.
- Points to built DLL, full class name for `App.cs`, `ShowQaPanelCommand.cs`.
- VendorId, assembly path, etc.

### Deliverable
User clicks Revit ribbon button → sees the BIM QA/QC Inspector window with sidebar navigation and empty views.

---

## Phase 2: ExternalEvent Bridge

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S1: revit-addin-architecture** — Follow the **Dispatcher plus ExternalEvent** pattern from [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md).
>
> **Apply S2: revit-api-safety-edge-cases** as the PRIMARY skill.
> - Execute the **Required Safety Workflow** (steps 1–6) from [SKILL.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/SKILL.md).
> - Answer all **Mandatory Questions** (lines 25–37) for each request type.
> - Build a **Scenario Matrix** using [edge-case-scenario-template.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/edge-case-scenario-template.md) for: RunScan, SelectElement, ZoomToElement, ApplyFix.
> - Implement **Guardrail Patterns** (e.g., `RequireProjectDocument`).
> - Check all **Red Flags** (line 74–81) and eliminate them.
>
> **Apply S4: revit-wpf-webview2-ui** (supporting).
> - Follow [external-event-message-contracts.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/references/external-event-message-contracts.md) for request/response contracts.
> - Implement all **Safety Checks** (validate type, validate payload, reject invalid state, disable duplicates, cancel at safe boundaries).

### Tasks

#### [NEW] `IRevitRequest.cs`
```csharp
public interface IRevitRequest
{
    string Name { get; }
    void Execute(UIApplication uiapp, Action<object> sendResponse);
}
```

#### [NEW] `RevitRequestDispatcher.cs`
- Thread-safe queue of `IRevitRequest`.
- `Enqueue(IRevitRequest)` → `_externalEvent.Raise()`.
- `TryDequeue(out IRevitRequest?)`.
- Prevent duplicate long-running requests (e.g., block second `RunScanRequest` while one is running).

#### [NEW] `RevitExternalEventHandler.cs`
- Implement `IExternalEventHandler`.
- In `Execute(UIApplication)`: dequeue all pending requests, execute each with try/catch.
- Catch exceptions at request boundary, log, and send error response.
- Guard: validate `uiapp.ActiveUIDocument` before each request.

#### [NEW] Request classes
- `RunScanRequest.cs`: Accepts `ScanOptions`, raises progress and completion callbacks.
- `SelectElementRequest.cs`: Accepts `ElementId`, selects in Revit.
- `ZoomToElementRequest.cs`: Accepts `ElementId`, zooms to element using `UIDocument.ShowElements`.
- `ApplyFixRequest.cs`: Accepts fix batch, wraps in `TransactionGroup`.
- `ExportReportRequest.cs`: Accepts format and path, generates report.

#### [NEW] `OperationResult.cs` (in Core)
- Generic `OperationResult<T>` with `Ok(T)` and `Fail(string)` — per S1 Result Pattern.

### Deliverable
WPF UI can safely invoke Revit API operations through the ExternalEvent bridge. Error messages flow back to the ViewModel.

---

## Phase 3: Core Domain Models & Profiles

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S3: revit-addin-data-parameters** as the PRIMARY skill.
> - Execute the **Required Workflow** (steps 1–6) from [SKILL.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/SKILL.md).
> - Produce a **Data Contract** (the template at lines 26–42) for the QA scan workflow.
> - Define **Parameter Identity Rules**: decide built-in vs. shared vs. display name lookup order.
> - Define the **Data Operation Type** as "Validate" → reference the table at line 57–64.
> - Produce a **Parameter Table** using [parameter-contracts.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/parameter-contracts.md) for common check parameters (Mark, Fire Rating, Department, etc.).
> - Define **Naming Contracts** using [naming-contracts.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/naming-contracts.md) for view/sheet/family naming rules.
>
> **Apply S1: revit-addin-architecture** (supporting) — all domain models go in `BimQaQc.Core` with no Revit references.

### Tasks

#### [NEW] Core Data Models (all in `BimQaQc.Core`)

| File | Description |
|---|---|
| `QaProfile.cs` | Profile ID, name, description, rules list, score weights |
| `RuleDefinition.cs` | Rule ID, name, category filter, parameter name, operator, expected value, allowed values, severity, message, fix suggestion, assigned discipline |
| `RuleOperator.cs` | Enum: `NotEmpty`, `Equals`, `NotEquals`, `Contains`, `StartsWith`, `RegexMatch`, `InAllowedValues`, `NumericGreaterThan`, `NumericLessThan` |
| `ScoreWeights.cs` | Error weight, warning weight, info weight |
| `QaIssue.cs` | Issue ID, fingerprint, rule ID, severity, status, element ID, unique ID, category, family, type, title, message, fix suggestion, assigned to, timestamps |
| `IssueSeverity.cs` | Enum: `Error`, `Warning`, `Info` |
| `IssueStatus.cs` | Enum: `Open`, `InProgress`, `Resolved`, `Ignored`, `AcceptedRisk` |
| `IssueDiscipline.cs` | Enum: `Architecture`, `Structure`, `Mechanical`, `Electrical`, `Plumbing`, `BimCoordination`, `Documentation`, `ManagementReview` |
| `IssueFingerprint.cs` | Generate deterministic fingerprint from: Rule ID + Element UniqueId + Parameter name |
| `ElementSnapshot.cs` | ElementId, UniqueId, Category, FamilyName, TypeName, Name, LevelName, WorksetName, `Dictionary<string, string?>` Parameters |
| `ScanOptions.cs` | Profile ID, scope enum, selected categories, selected element IDs |
| `ScanScope.cs` | Enum: `WholeModel`, `SelectedCategories`, `CurrentSelection` |
| `ScanResult.cs` | Scan ID, timestamp, profile used, scope, issues list, element count, duration, health score |

#### [NEW] Profile Loading (in `BimQaQc.Core/Profiles`)
- `ProfileLoader.cs`: Load `QaProfile` from JSON files.
- `ProfileValidator.cs`: Validate required fields, rule operator compatibility, severity values.

#### [NEW] Sample Profiles (in `profiles/`)
- `general-model-qa.json`: 15–20 common rules (required parameters, naming standards).
- `pre-delivery-qa.json`: Stricter checks for handover.
- `coordination-qa.json`: Cross-discipline checks.
- `ifc-export-qa.json`: IFC-specific parameter checks.

#### [NEW] Unit Tests
- `ProfileLoaderTests.cs`: Valid profile, missing fields, invalid operator, empty rules.

### Deliverable
Plugin can load, validate, and display QA profiles. All domain models are Revit-independent and unit-testable.

---

## Phase 4: MVP Rule Engine

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S3: revit-addin-data-parameters** — Reference the **Data Operation Type** "Validate" from [data-operation-schema.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/data-operation-schema.md). Each rule is a validation operation.
>
> **Apply S1: revit-addin-architecture** (supporting) — Rules must follow the **Strategy Pattern** from [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md). Each rule type is a strategy implementation. Rules consume `ElementSnapshot` DTOs, **never** `Autodesk.Revit.DB.Element`.
>
> **Apply S5: revit-addin-testing-release** (supporting) — Write comprehensive unit tests for all rule types.

### Tasks

#### [NEW] Rule Engine (in `BimQaQc.Core/Rules`)

| File | Description |
|---|---|
| `IRule.cs` | Interface: `IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)` |
| `RuleEngine.cs` | Orchestrator: takes profile + list of snapshots, dispatches each snapshot to matching rules, collects issues, generates fingerprints |
| `RuleFactory.cs` | Maps `RuleOperator` enum to `IRule` implementation |
| `RequiredParameterRule.cs` | `NotEmpty` operator — checks parameter exists and is not null/empty/whitespace |
| `NamingConventionRule.cs` | `StartsWith`, `Contains` — validates element/view/sheet names |
| `AllowedValuesRule.cs` | `InAllowedValues`, `Equals`, `NotEquals` — validates against approved values list |
| `NumericRangeRule.cs` | `NumericGreaterThan`, `NumericLessThan` — validates numeric parameters |
| `RegexRule.cs` | `RegexMatch` — validates against a regex pattern |

#### Key Design Decisions
- Rules return `IReadOnlyList<QaIssue>` (one snapshot can trigger multiple issues from different rule definitions).
- `RuleEngine.Evaluate(QaProfile profile, IReadOnlyList<ElementSnapshot> snapshots)` → `ScanResult`.
- Category filtering happens before rule dispatch (performance optimization).
- Fingerprint generation is deterministic: `SHA256(ruleId + elementUniqueId + parameterName)`.

#### [NEW] Unit Tests
- Test each rule type with valid, invalid, edge-case, and null inputs.
- Test `RuleEngine` with multi-rule profiles.
- Test fingerprint stability across identical inputs.

### Deliverable
Core rule engine evaluates element snapshots without any Revit dependency. 100% unit-tested.

---

## Phase 5: Revit Element Collection

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S2: revit-api-safety-edge-cases** as the PRIMARY skill.
> - Build a **Scenario Matrix** for the collection workflow using [edge-case-scenario-template.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/edge-case-scenario-template.md).
> - Check all items in [revit-api-risk-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/revit-api-risk-checklist.md), especially: Element Access, Collection and Performance, Linked Models, Exceptions.
> - Follow [parameter-edge-cases.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/parameter-edge-cases.md) for all parameter reads.
> - Handle: null parameters, wrong StorageType, instance vs type confusion, localized names, empty strings.
>
> **Apply S3: revit-addin-data-parameters** — Use the **Parameter Table** and **Read Decisions** from [parameter-contracts.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/parameter-contracts.md). Define instance-then-type lookup order. Handle missing bindings explicitly.
>
> **Apply S1: revit-addin-architecture** (supporting) — Element collection is a **RevitService**. It produces `ElementSnapshot` DTOs. It must not contain business logic.

### Tasks

#### [NEW] `ElementSnapshotCollector.cs` (in `RevitServices/`)
- Use `FilteredElementCollector` with **native category filters first**, then LINQ.
- Collect by category list from `ScanOptions`.
- For each element, read:
  - `ElementId`, `UniqueId`
  - Category name
  - Family name, Type name, Element name
  - Level name (if available)
  - Workset name (if workshared)
  - All instance parameters as `Dictionary<string, string?>`
  - Type parameters (with fallback) as specified in profile rules
- Convert to `ElementSnapshot` DTO.
- **Batch processing**: Process in batches of 500 elements.
- **Progress reporting**: Send progress after each batch via callback.
- **Cancellation**: Check cancellation token between batches.
- **Guard**: Handle null elements from `GetElement()` gracefully.

#### [NEW] `ParameterReader.cs` (in `RevitServices/`)
- Read parameter by name with null-safe handling.
- Support instance-first, then type fallback.
- Handle `StorageType`: String, Integer, Double (with unit conversion), ElementId.
- Trim whitespace from string values.
- Convert numeric values to string representation.
- Handle missing parameters → return `null`.

#### [NEW] `RevitDocumentContext.cs`
- Wrap `Document` access.
- Expose project name, file path, Revit version, worksharing status.
- Guard against family documents.

#### [NEW] `ElementNavigator.cs`
- `SelectElement(UIDocument, ElementId)` — select and highlight.
- `ZoomToElement(UIDocument, ElementId)` — use `UIDocument.ShowElements()`.
- Guard: verify element exists before navigation.

### Deliverable
Plugin scans real Revit elements into snapshots. Handles large models with batching and progress.

---

## Phase 6: Scan Results Dashboard UI

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S4: revit-wpf-webview2-ui** as the PRIMARY skill.
> - Follow the **UI Product Rules** (lines 57–66): build the tool screen, not a landing page. Dense but readable. Tables, filters, status badges, progress bars, score cards.
> - Implement all **Required States** (lines 68–79): no document, scan running, cancellation, partial success, errors.
> - Review with [ui-quality-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/references/ui-quality-checklist.md) — check layout at 1000px width, text overflow, empty/loading/error states.
> - The visual design MUST match the **Dashboard** Stitch screen exactly (colors, typography, layout, component styles).

### Tasks

#### [NEW] `DashboardView.xaml`
Match the Stitch **"Dashboard - BIM QA/QC Inspector"** screen:
- **Header bar**: Profile selector dropdown, scan scope selector, "Run Scan" primary button.
- **Score card row**: Overall Model Health (circular gauge 0–100), Data Completeness, Naming Compliance, Documentation Readiness, Delivery Readiness.
- **Severity summary cards**: Errors (red), Warnings (amber), Info (blue) — count + icon.
- **Category breakdown**: Horizontal bar chart or table showing issues per category.
- **Before/After panel** (initially hidden until second scan): Previous vs Current comparison.
- **Progress overlay**: Shown during scan — progress bar, batch label, cancel button.

#### [NEW] `DashboardViewModel.cs`
- Bind to `ScanResult`, `ModelHealthScore`, `QaProfile` list.
- Commands: `RunScanCommand`, `CancelScanCommand`, `ChangeProfileCommand`.
- Properties: `IsScanning`, `HasResults`, `ProgressPercentage`, `ProgressLabel`.
- States: NoDocument, Ready, Scanning, Results, Error.

#### [NEW] Reusable Controls
- `ScoreCard.xaml`: Circular percentage gauge with color gradient.
- `SeverityBadge.xaml`: Small rectangular badge with status color.
- `ProgressPanel.xaml`: Progress bar + label + cancel button.

### Deliverable
User runs a scan and sees a rich dashboard with model health score, severity summary, and category breakdown.

---

## Phase 7: Issue Table & Navigator

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S4: revit-wpf-webview2-ui** as the PRIMARY skill.
> - Match the Stitch **"Issues - BIM QA/QC Inspector"** screen design exactly.
> - Follow **UI Product Rules**: filterable data table with zebra striping, hover states, status badges, action icon buttons.
> - Implement all **Required States**: empty (no issues), loaded, filtered-empty, stale element.
>
> **Apply S2: revit-api-safety-edge-cases** (supporting).
> - When selecting/zooming to an element, the element may have been deleted since the scan. Use `Document.GetElement(id)` at action time and handle null per [revit-api-risk-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/revit-api-risk-checklist.md) → "Resolve ElementId at the last possible moment."
> - Show user message: "This element no longer exists in the model."

### Tasks

#### [NEW] `IssuesView.xaml`
Match the Stitch **"Issues - BIM QA/QC Inspector"** screen:
- **Filter bar** (top): Severity dropdown, Status dropdown, Category dropdown, Discipline dropdown, Search text box, Clear Filters button.
- **Issue table**: Columns — Severity icon, Title, Category, Element ID, Parameter, Status badge, Discipline, Actions (Select, Zoom, Copy ID).
  - Zebra striping (alternate rows `#F9FAFB`).
  - Hover state (`#E6F4FA`).
  - Table data font: 11px Inter.
  - Column headers: 10px Inter uppercase (Label Caps).
- **Issue detail panel** (right side or bottom split): Selected issue shows full message, fix suggestion, element metadata (Family, Type, Level, Workset), status changer, note field.
- **Batch actions toolbar**: "Select All", "Apply Auto-Fix" (only when fixable issues selected), "Export Selection".

#### [NEW] `IssuesViewModel.cs`
- `ObservableCollection<QaIssueViewModel>` bound to table.
- Filter properties: `SelectedSeverity`, `SelectedStatus`, `SelectedCategory`, `SelectedDiscipline`, `SearchText`.
- Commands: `SelectElementCommand`, `ZoomToElementCommand`, `CopyElementIdCommand`, `ChangeStatusCommand`, `AddNoteCommand`.
- Selected issue detail binding.

#### [NEW] `IssueDetailPanel.xaml`
- Shows: Title, Message, FixSuggestion, ElementId, UniqueId, Category, Family, Type, Level, Workset, Rule ID.
- Status dropdown for status change.
- Note text field with save.

### Deliverable
User navigates issues in a filterable table and clicks to select/zoom to elements in Revit.

---

## Phase 8: Report Export

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S3: revit-addin-data-parameters** (supporting) — The report is an **Export** data operation. Follow [data-operation-schema.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/data-operation-schema.md) operation type "Export".
>
> **Apply S1: revit-addin-architecture** (supporting) — Report writers follow the **Writer/Strategy Pattern** from [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md). CSV and HTML are strategy implementations.
>
> **Apply S5: revit-addin-testing-release** (supporting) — Write unit tests for report content correctness.

### Tasks

#### [NEW] Report Infrastructure (in `BimQaQc.Core/Reports`)

| File | Description |
|---|---|
| `ReportModel.cs` | Aggregates: project name, file name, scan timestamp, Revit version, profile, scope, health score, severity summary, category summary, top repeated rules, full issue list |
| `ReportSection.cs` | Section header, table rows, metadata pairs |
| `CsvReportWriter.cs` | Uses `CsvHelper`. Columns: Severity, Title, Category, ElementId, UniqueId, Family, Type, Parameter, Status, Discipline, Message, FixSuggestion |
| `HtmlReportWriter.cs` | Generates self-contained HTML with inline CSS matching Stitch design tokens. Sections: header, score card, severity cards, category table, issue table, footer with timestamps |

#### [MODIFY] `MainViewModel.cs`
- Add `ExportReportCommand` with format selection (CSV / HTML).
- Show save file dialog.
- Option to open HTML after export.

#### [NEW] Unit Tests
- `CsvReportWriterTests.cs`: Verify column headers, row content, special character escaping.
- `HtmlReportWriterTests.cs`: Verify HTML structure, score rendering, issue table content.

### Deliverable
User exports CSV or HTML report. HTML report is visually polished with the Stitch design system.

---

## Phase 9: Scan History & Before/After Tracking

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S3: revit-addin-data-parameters** — This is a **Sync/Read** data operation. Define matching key (issue fingerprint) for cross-scan comparison. Follow [data-operation-schema.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/data-operation-schema.md).
>
> **Apply S1: revit-addin-architecture** (supporting) — Persistence is in `BimQaQc.Infrastructure` using the **Repository Pattern** from [design-patterns.md](file:///d:/QA-Revit2024%20plugin/revit-addin-architecture/references/design-patterns.md).

### Tasks

#### [NEW] Persistence (in `BimQaQc.Infrastructure/Persistence`)
- `ScanHistoryRepository.cs`: Store scan results as JSON files per project. File naming: `{ProjectName}_{Timestamp}.json`.
- `IssueStatusRepository.cs`: Store user-assigned statuses and notes. Keyed by issue fingerprint.
- `JsonFileStore.cs`: Generic JSON file read/write helper.
- Storage location: `%AppData%\BimQaQc\History\{ProjectGUID}\`.

#### [NEW] Before/After Logic (in `BimQaQc.Core`)
- Compare current scan fingerprints with previous scan fingerprints.
- Calculate: Fixed (in previous, not in current), New (in current, not in previous), Remaining, Repeated.
- Calculate score delta.

#### [MODIFY] `DashboardView.xaml`
- Add Before/After comparison panel (visible after second scan).
- Show: Previous issues count, Current count, Fixed, New, Remaining, Score trend.

### Deliverable
Plugin tracks scan history and shows what improved or regressed between scans.

---

## Phase 10: Rule Builder UI

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S4: revit-wpf-webview2-ui** as the PRIMARY skill.
> - Match the Stitch **"Rule Builder - BIM QA/QC Inspector"** screen design exactly.
> - Follow **UI Product Rules**: form-based rule creation with preview.
>
> **Apply S3: revit-addin-data-parameters** (supporting) — The rule builder creates validation rules. Follow the **Naming Contracts** from [naming-contracts.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/naming-contracts.md) for naming rule patterns.

### Tasks

#### [NEW] `RuleBuilderView.xaml`
Match the Stitch **"Rule Builder - BIM QA/QC Inspector"** screen:
- **Profile selector**: Dropdown to choose which profile to edit/extend.
- **Existing rules list**: Table of rules in the selected profile (name, category, operator, severity).
- **Rule form**: Category dropdown, Parameter name text field, Condition dropdown (all `RuleOperator` values), Expected value / allowed values input, Severity radio buttons (Error/Warning/Info), Message text area, Fix suggestion text area, Assigned discipline dropdown.
- **Actions**: Save Rule, Test Rule (dry run on current model), Delete Rule.
- **Validation**: Highlight missing required fields. Prevent saving invalid rules.

#### [NEW] `RuleBuilderViewModel.cs`
- Bind to `QaProfile`, `RuleDefinition`.
- Commands: `SaveRuleCommand`, `TestRuleCommand`, `DeleteRuleCommand`, `NewRuleCommand`.
- Validation via `INotifyDataErrorInfo`.

### Deliverable
Users create custom QA rules without editing JSON. Rules are validated and saved to profiles.

---

## Phase 11: Safe Auto-Fix

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S2: revit-api-safety-edge-cases** as the PRIMARY skill.
> - Build a **Scenario Matrix** for each fix type using [edge-case-scenario-template.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/edge-case-scenario-template.md).
> - Follow [transaction-and-worksharing.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/transaction-and-worksharing.md) for the **Safe Write Workflow**: Validate → Resolve → Check permissions → Preview → Transaction → Apply → Report.
> - Follow [parameter-edge-cases.md](file:///d:/QA-Revit2024%20plugin/revit-api-safety-edge-cases/references/parameter-edge-cases.md) **Write Rules**: check `IsReadOnly`, check `StorageType`, confirm before overwrite.
> - Use `TransactionGroup` so all fixes in a batch become one undo item.
> - Handle: read-only params, workshared ownership, deleted elements, partial failures.
>
> **Apply S3: revit-addin-data-parameters** (supporting) — Each fix is a **Write** data operation. Follow [data-operation-schema.md](file:///d:/QA-Revit2024%20plugin/revit-addin-data-parameters/references/data-operation-schema.md) with `preview.requiredBeforeWrite = true`.

### Tasks

#### [NEW] Fix Infrastructure (in `BimQaQc.Core/Fixes`)

| File | Description |
|---|---|
| `IFixProvider.cs` | Interface: `bool CanFix(QaIssue)`, `FixPreview GeneratePreview(QaIssue, ElementSnapshot)`, `FixResult Apply(...)` |
| `FixPreview.cs` | Issue ID, parameter name, old value, new value, fix description |
| `FixResult.cs` | Issue ID, success, message |
| `TrimSpacesFixProvider.cs` | Trim leading/trailing whitespace from text parameter values |
| `CasingFixProvider.cs` | Convert to Title Case / UPPER CASE / lower case per rule definition |
| `DefaultValueFixProvider.cs` | Fill empty parameters with configured default (e.g., "PENDING_REVIEW", "N/A") |

#### [NEW] `FixPreviewDialog.xaml`
- Modal dialog showing: list of proposed fixes.
- Table: Issue title, Parameter, Old Value → New Value.
- Confirm / Cancel buttons.
- Warning banner: "These changes will modify the Revit model. You can undo using Revit's Undo command."

#### [NEW] `ApplyFixRequest.cs` (in `ExternalEvents/Requests`)
- Accepts list of `FixPreview` items.
- Opens `TransactionGroup("BIM QA/QC Auto-Fix")`.
- For each fix: open `Transaction`, apply parameter change, commit.
- Commit `TransactionGroup` → single undo item.
- Report: success count, skipped count (read-only/missing), failed count.

### Deliverable
Plugin applies safe auto-fixes with preview and user confirmation. Revit Undo works as expected.

---

## Phase 12: Hardening, Testing & Packaging

### Skill Directives for Executing LLM

> [!IMPORTANT]
> **Apply S5: revit-addin-testing-release** as the PRIMARY skill.
> - Execute the **Required Workflow** (steps 1–7) from [SKILL.md](file:///d:/QA-Revit2024%20plugin/revit-addin-testing-release/SKILL.md).
> - Produce the **Release Evidence** template (lines 36–48).
> - Run all **Minimum Smoke Tests** (lines 52–62).
> - Validate `.addin` manifest and install paths.
> - Build the **Test Matrix** for Revit 2024.
> - Package binaries, profiles, and configuration files.
> - Write release notes with known limitations and rollback steps.
>
> **Apply S2: revit-api-safety-edge-cases** (supporting) — Final edge-case sweep.
> - Re-check all **Red Flags** (lines 74–81 of the skill).
> - Verify all **Guardrail Patterns** are in place.
>
> **Apply S4: revit-wpf-webview2-ui** (supporting) — Final UI quality review.
> - Run through [ui-quality-checklist.md](file:///d:/QA-Revit2024%20plugin/revit-wpf-webview2-ui/references/ui-quality-checklist.md) one final time.
> - Verify all Required States are handled.

### Tasks

#### Performance Testing
- Test on small model (< 100 elements), medium (1,000–5,000), large (10,000–50,000+).
- Verify batching and cancellation work.
- Optimize `FilteredElementCollector` usage if needed.

#### Error Handling Sweep
- Verify all user-facing error messages are clear, recoverable, and non-technical.
- Verify logging captures: operation name, Revit version, document title, error details.

#### Packaging
- Build Release configuration.
- Copy output DLLs, `.addin` manifest, default profiles to installer staging folder.
- Verify `.addin` manifest points to correct assembly paths.
- Check Revit loads the add-in without errors on clean machine.

#### [NEW] `installer/BimQaQcInstaller.wxs` (or PowerShell script)
- Copy DLLs to install folder.
- Copy `.addin` manifest to `%AppData%\Autodesk\Revit\Addins\2024\`.
- Copy default profiles to `%AppData%\BimQaQc\Profiles\`.

#### Smoke Test Matrix

| Test | Expected Result |
|---|---|
| Revit 2024 starts with add-in | No load errors |
| Ribbon tab appears | "BIM QA/QC" tab with "Open Inspector" button |
| No active document → button disabled | `ProjectDocumentAvailability` hides button |
| Open Inspector | Modeless window appears |
| Run scan with General QA profile | Dashboard shows results |
| Click issue → Select element | Element highlighted in Revit |
| Click issue → Zoom to element | View zooms to element |
| Export CSV report | File saved, opens correctly |
| Export HTML report | File saved, opens in browser |
| Apply auto-fix (trim spaces) | Value trimmed, undo works |
| Close and reopen Inspector | Previous scan history available |

### Deliverable
Plugin is tested, packaged, and ready for internal pilot on Revit 2024.

---

## Verification Plan

### Automated Tests
```
dotnet test BimQaQc.Core.Tests
```
- All rule types: edge cases, null inputs, empty values, boundary conditions.
- Score calculator: weighted deductions, normalization.
- Issue fingerprint: deterministic and stable.
- Profile loader: valid JSON, malformed JSON, missing fields.
- Report writers: CSV/HTML content correctness.
- Fix providers: preview generation, edge cases.

### Manual Verification
- Install on Revit 2024 using `.addin` manifest.
- Open sample Revit model with intentional QA issues (missing Fire Rating on doors, bad naming on sheets, empty Room departments, etc.).
- Run full QA workflow: Select profile → Run scan → Review dashboard → Filter issues → Navigate to elements → Apply auto-fix → Rescan → Compare → Export report.
- Test with small, medium, and large models.
- Test with workshared models.
- Test with family documents (should be blocked).
- Test with read-only documents (scanning should work, fixes should be blocked).

---

## Summary: Skill Application Quick-Reference

The executing LLM **must** treat this table as a mandatory checklist. Before writing code for any phase, it must **first read** the designated skill's `SKILL.md` and follow its Required Workflow.

| Phase | Primary Skill(s) | Key Actions |
|---|---|---|
| **0: Setup** | S1 Architecture | Produce Architecture Contract. Apply Layering Rules. Map files per project-structure.md. |
| **1: Shell + WPF** | S1 Architecture, S4 UI | Thin Command Pattern. MVVM setup. Design system XAML. UI quality checklist. |
| **2: ExternalEvent** | S2 Safety, S4 UI | Scenario Matrix for every request type. Guardrail patterns. ExternalEvent contracts. |
| **3: Domain Models** | S3 Data Parameters | Data Contract. Parameter Table. Parameter Identity Rules. Naming Contracts. |
| **4: Rule Engine** | S3 Data Parameters, S1 Architecture | Strategy Pattern for rules. Validate operation type. Unit tests. |
| **5: Element Collection** | S2 Safety, S3 Data Parameters | Scenario Matrix for collection. Parameter edge cases. Batch + cancel. |
| **6: Dashboard UI** | S4 UI | Match Stitch dashboard screen. All Required States. UI quality checklist. |
| **7: Issue Table** | S4 UI, S2 Safety | Match Stitch issues screen. Stale element handling. Filter bar. |
| **8: Reports** | S3 Data Parameters, S1 Architecture | Export data operation. Writer Strategy Pattern. Unit tests. |
| **9: Scan History** | S3 Data Parameters, S1 Architecture | Sync data operation. Repository Pattern. Fingerprint matching. |
| **10: Rule Builder** | S4 UI, S3 Data Parameters | Match Stitch rule builder screen. Naming contracts. Form validation. |
| **11: Auto-Fix** | S2 Safety, S3 Data Parameters | Scenario Matrix per fix type. Safe Write Workflow. TransactionGroup. |
| **12: Hardening** | S5 Testing Release, S2 Safety, S4 UI | Release Evidence. Smoke Test Matrix. Packaging. Final checklists. |
