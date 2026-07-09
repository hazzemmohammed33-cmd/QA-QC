# Phase 3 QA Scan Data Contract

Feature: BIM QA/QC Inspector core domain models and profile loading.
Data direction: Validate. Profiles define validation rules; scans read model snapshots and produce issues without modifying Revit.
Model scope: Whole model, selected categories, or current selection, represented by `ScanScope`.
Target categories: Common project model and documentation categories including Doors, Walls, Rooms, Sheets, Views, Families, Levels, Spaces, and MEP elements.
Instance/type behavior: Read instance parameters first. Type fallback is allowed only when the rule/profile explicitly relies on type data or the collector includes type parameters for that rule.
Parameter identities: Built-in parameter id, then shared parameter GUID, then project/company parameter name plus binding definition, then display name as documented fallback.
External data source: JSON QA profile files in `profiles/` and later user profile folders.
External data destination: In-memory `ScanResult` in Phase 3. Persistence begins in Phase 9.
Matching key: Issue fingerprint from `RuleId + ElementUniqueId + ParameterName`.
Validation rules: Rule definitions specify category filter, parameter name, operator, expected value or allowed values, severity, message, fix suggestion, and discipline.
Unit conversions: Phase 3 stores snapshot parameter values as strings. Revit unit conversion is deferred to Phase 5 parameter reading; numeric validation in Phase 4 parses invariant strings.
Conflict behavior: Invalid profiles are rejected with validation errors. Missing model values become QA issues during scan evaluation, not loader exceptions.
Missing data behavior: Missing profile fields fail validation. Missing model parameters are reported by rule evaluation.
Write permissions: No writes in Phase 3.
Preview required: No, because Phase 3 is validate-only and read-only.
Rollback/undo behavior: Not applicable for Phase 3.

## Operation Config

```json
{
  "id": "bim-qa-scan",
  "name": "BIM QA/QC Scan",
  "operationType": "Validate",
  "scope": {
    "categories": ["Doors", "Walls", "Rooms", "Sheets", "Views"],
    "includeTypes": true,
    "includeInstances": true,
    "includeLinkedModels": false
  },
  "matching": {
    "key": "IssueFingerprint",
    "fallbackKeys": ["RuleId", "ElementUniqueId", "ParameterName"],
    "allowDuplicates": false
  },
  "conflicts": {
    "onMissingElement": "SkipAndReport",
    "onMissingParameter": "SkipFieldAndReport",
    "onReadOnlyParameter": "SkipFieldAndReport",
    "onDuplicateKey": "StopOperation"
  },
  "preview": {
    "requiredBeforeWrite": false,
    "showOldAndNewValues": false
  }
}
```

## Parameter Table

| Parameter | Identity | Binding | Categories | Instance/Type | Direction | Required | Conversion | Missing behavior |
|---|---|---|---|---|---|---|---|---|
| Mark | `BuiltInParameter.ALL_MODEL_MARK` | Built-in | Doors, Windows, Generic Models, Structural Framing | Instance | Read | Yes | Text trim | Create required-parameter issue |
| Fire Rating | Shared GUID or agreed project name | Shared/project | Doors, Walls | InstanceThenType | Read | Optional per profile | Text trim | Leave blank unless rule requires it |
| Department | Project parameter name `Department` | Project | Rooms, Spaces | Instance | Read | Yes for handover profiles | Text trim | Create required-parameter issue |
| Sheet Number | `BuiltInParameter.SHEET_NUMBER` | Built-in | Sheets | Instance | Read | Yes | Text trim | Create naming/documentation issue |
| Sheet Name | `BuiltInParameter.SHEET_NAME` | Built-in | Sheets | Instance | Read | Yes | Text trim | Create naming/documentation issue |
| View Name | Built-in view name or element name | Built-in | Views | Instance | Read | Yes | Text trim | Create naming issue |
| Type Name | Built-in type name or type metadata | Built-in | Model elements | Type | Read | Optional | Text trim | Leave blank unless rule requires it |
| Family Name | Element family metadata | Revit metadata | Component families | Type | Read | Optional | Text trim | Leave blank unless rule requires it |
| Level | Level relationship metadata | Revit metadata | Model elements | Instance | Read | Optional | Text trim | Leave blank unless rule requires it |
| Workset | Worksharing metadata | Revit metadata | Workshared models | Instance | Read | Optional | Text trim | Leave blank |
| IFC Export As | Shared/project parameter name | Shared/project | Model elements | InstanceThenType | Read | Required for IFC profile | Text trim | Create IFC readiness issue |
| COBie Type Category | Shared/project parameter name | Shared/project | Assets/equipment | Type | Read | Required for delivery profile | Text trim | Create delivery readiness issue |

## Naming Contracts

| Object | Pattern | Regex | Valid examples | Collision behavior | Auto-change allowed |
|---|---|---|---|---|---|
| Sheets | `DISC-### - Name` | `^[A-Z]{1,3}-\\d{3} - .+$` | `A-101 - Floor Plan` | Report validation issue | No |
| Views | `DISC_LEVEL_VIEWTYPE` | `^[A-Z]{2,4}_L\\d{2}_.+$` | `ARC_L02_FloorPlan` | Report validation issue | No in Phase 3 |
| Families | `DISC_Category_Descriptor` | `^[A-Z]{2,4}_[A-Za-z0-9]+_.+$` | `ARC_Door_SingleFlush` | Report validation issue | No |
| Types | `Descriptor_Size_Rating` | `^[A-Za-z0-9]+([_-][A-Za-z0-9]+)+$` | `SingleFlush_900x2100_FR60` | Report validation issue | No |
| Export files | `{Project}_{Date}_{Discipline}` | `^[A-Za-z0-9_-]+$` | `Tower_2026-07-06_ARC` | Ask before overwrite in report phase | Yes after preview |

## Validation And Conflict Rules

- `QaProfile.Id`, `Name`, and at least one rule are required.
- Every `RuleDefinition` requires `Id`, `Name`, `Operator`, `Severity`, `Message`, and `AssignedDiscipline`.
- Parameter-based operators require `ParameterName`.
- `RegexMatch` requires `ExpectedValue` as a regex pattern.
- `InAllowedValues` requires at least one allowed value.
- Numeric operators require a parseable numeric `ExpectedValue`.
- `NotEmpty` does not require expected or allowed values.
- Duplicate rule IDs fail validation.

## Revit API Edge Cases To Test Later

- Missing parameter binding.
- Duplicate display-name parameters.
- Localized parameter names.
- Instance/type fallback confusion.
- Linked model values.
- Deleted/stale elements between scan and navigation.
- Huge models requiring batched collection.

## DTO And Service Boundaries

- `BimQaQc.Core.Profiles`: profile/rule definitions, loader, validator.
- `BimQaQc.Core.Issues`: issue models, status/severity/discipline enums, fingerprint generation.
- `BimQaQc.Core.Scanning`: scan options, scope, snapshot, result.
- `BimQaQc.Core.Scoring`: score DTOs for later calculation.
- `BimQaQc.RevitAddin.RevitServices`: future Revit element collection into `ElementSnapshot`.
