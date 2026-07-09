# Release Checklist

## Build

- Release configuration builds successfully.
- Output folder contains only required files.
- Revit API references are handled intentionally.
- Web assets are built and copied if WebView2 is used.
- Default configuration files and templates are included.
- Version number is updated.

## Install

- `.addin` manifest path is correct.
- Assembly path in manifest is correct.
- AddInId is stable and unique.
- VendorId is present.
- Command text and descriptions are user-facing.
- WebView2 runtime dependency is documented or checked.

## Runtime

- Revit starts without load errors.
- Commands behave correctly with no active document.
- Commands fail safely in unsupported document types.
- Transactions commit or roll back cleanly.
- Failure messages are user-actionable.
- Logs are created for unexpected errors.

## Documentation

- Release notes list new features, fixes, supported Revit versions, known limitations, and rollback steps.
- Install instructions are short and version-specific.
- Smoke test evidence is attached or summarized.

## Verdict

Release only when:

- Core tests pass.
- Manual matrix passes for supported versions or known failures are accepted.
- Packaging is tested from a clean install path.
- Rollback is documented.
