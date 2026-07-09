# Phase 10 Rule Builder Contract

Feature: Rule Builder UI
UI surface: Modeless WPF rule builder view
Data direction: validate/write
Naming contract: configurable validation rule patterns
ExternalEvent needs: TestRule dry run through RevitRequestDispatcher

## Data Contract

Feature: Custom QA validation rule authoring
Data direction: validate/write
Model scope: selected profile rules, optionally current Revit project for dry-run testing
Target categories: user-selected category filter values such as Doors, Windows, Rooms, Sheets, Views, Families, Model Elements, Assets
Instance/type behavior: rules define parameter lookup intent; scanning remains instance-first with type fallback through existing scanner behavior
Parameter identities: display names accepted for user-created MVP rules; built-in IDs/shared GUIDs remain preferred for future hardening
External data source: bundled profile JSON files and `%AppData%\BimQaQc\Profiles`
External data destination: `%AppData%\BimQaQc\Profiles\{ProfileId}.json`
Matching key: `RuleDefinition.Id`
Validation rules: required name, category, message, parameter name when operator requires it, expected value for comparison/regex/numeric operators, allowed values for `InAllowedValues`
Unit conversions: none in the builder; numeric rules store invariant text values for the rule engine
Conflict behavior: saving an existing rule replaces the matching `RuleDefinition.Id`; new rules receive deterministic IDs from the rule name
Missing data behavior: missing required fields are shown as validation errors and block save/test
Write permissions: file-system profile writes only; no Revit model write
Preview required: no for profile JSON writes; yes for future Revit model writes
Rollback/undo behavior: profile saves overwrite JSON atomically at file level; Revit undo is not involved

## Naming Contract

Rule names are user-entered and converted into deterministic IDs by lowercasing, replacing unsupported characters with hyphens, and preserving existing IDs when editing. Naming validation rules can store regex patterns such as `^[A-Z]{1,3}-\d{3}$` for sheets and `^[A-Z]{2,4}_L\d{2}_.+$` for views.

## UI Contract

The Rule Builder screen exposes a compact Revit tool layout: profile selector, existing rules table, rule form, validation summary, and actions for new, save, test, and delete. It uses WPF MVVM only; code-behind initializes controls, while `RuleBuilderViewModel` owns state, commands, validation, and file persistence.
