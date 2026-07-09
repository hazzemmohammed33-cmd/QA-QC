# Phase 4 Rule Engine Contract

Feature: MVP rule engine for BIM QA/QC Inspector.
Data direction: Validate.
Model scope: In-memory `ElementSnapshot` instances collected later by Revit services.
Target categories: Any profile-defined category. Rule dispatch filters snapshots by `RuleDefinition.CategoryFilter` before evaluating.
Instance/type behavior: Rule strategies read values from `ElementSnapshot.Parameters`; instance/type fallback is resolved before snapshots reach Core.
Parameter identities: Rule definitions refer to normalized parameter names from profiles. Revit built-in/shared/display-name resolution is deferred to Phase 5.
External data source: `QaProfile` already loaded from JSON.
External data destination: `ScanResult` containing `QaIssue` items.
Matching key: SHA256 issue fingerprint from `RuleId + ElementUniqueId + ParameterName`.
Validation rules: `NotEmpty`, `Equals`, `NotEquals`, `Contains`, `StartsWith`, `RegexMatch`, `InAllowedValues`, `NumericGreaterThan`, and `NumericLessThan`.
Unit conversions: Numeric rules parse invariant numeric strings from snapshots. Revit unit conversion remains outside Core.
Conflict behavior: Unsupported operators fail through `RuleFactory`; invalid profiles should be caught by `ProfileValidator`.
Missing data behavior: Missing parameter values become issues for parameter validation rules.
Write permissions: No writes.
Preview required: No.
Rollback/undo behavior: Not applicable.

## Strategy Mapping

| Operator | Strategy |
|---|---|
| `NotEmpty` | `RequiredParameterRule` |
| `StartsWith`, `Contains` | `NamingConventionRule` |
| `InAllowedValues`, `Equals`, `NotEquals` | `AllowedValuesRule` |
| `NumericGreaterThan`, `NumericLessThan` | `NumericRangeRule` |
| `RegexMatch` | `RegexRule` |

## Boundaries

- `BimQaQc.Core.Rules` must not reference Revit API.
- Strategies consume `ElementSnapshot` and `RuleDefinition`.
- Strategies return zero or one `QaIssue` for each snapshot/rule pair in Phase 4.
- `RuleEngine` may produce multiple issues for a single snapshot when multiple rules fail.
