# Revit API Risk Checklist

## Context

- `UIApplication` exists.
- `ActiveUIDocument` exists.
- `Document` is not null.
- Tool supports the current document type.
- Command availability hides invalid contexts when possible.
- Modeless UI actions use `ExternalEvent`.

## Element Access

- Resolve `ElementId` at the last possible moment.
- Treat `Document.GetElement(id)` returning null as normal.
- Do not persist `ElementId` as the only cross-session key.
- Use `UniqueId` for record tracking inside the same model lineage.
- Use category checks before casting.
- Handle element types separately from element instances.

## Collection and Performance

- Use `FilteredElementCollector` with native filters first.
- Filter by class/category before LINQ.
- Avoid expanding every element wrapper when only IDs are needed.
- For long operations, batch work and report progress.
- Allow cancellation between batches.
- Do not open transactions for read-only collection or validation.

## Geometry

- Treat geometry extraction as expensive.
- Handle null geometry.
- Handle view-dependent geometry.
- Avoid geometry checks in MVP unless required.
- Do not assume units are meters or millimeters; Revit internal length is feet.

## Linked Models

- Decide if linked documents are read-only, ignored, or processed separately.
- Do not write to linked model elements through host document logic.
- Report link name and linked element ID when showing linked results.

## Exceptions

- Catch exceptions at command/request boundaries.
- Do not swallow exceptions inside loops without recording the affected element.
- Return partial results for multi-element operations when safe.
- Log exception type, message, operation, document title, and element ID.
