# Revit Desktop UI Quality Checklist

## Layout

- Works at 1440x900 and docked widths around 1000-1100 px.
- Main workflow is visible without reading instructions.
- Dense data tables remain scannable.
- Details panel does not cover primary actions.
- Text does not overflow buttons or table cells.

## Controls

- Use dropdowns for configurations and scopes.
- Use checkboxes/toggles for filters.
- Use icon buttons for select, zoom, isolate, export, settings.
- Use progress bar plus current operation label for long operations.
- Use disabled states with reasons where possible.

## States

- Empty state: tells what action to take.
- Loading state: shows progress and current task.
- Error state: tells what happened and how to recover.
- Partial success: reports changed, skipped, and failed items.
- Stale data: prompts rerun or refresh.

## Revit Fit

- Avoid marketing copy.
- Avoid decorative visuals.
- Prioritize tools, tables, filters, and inspection panels.
- Use severity colors consistently.
- Do not hide critical actions behind hover-only UI.
