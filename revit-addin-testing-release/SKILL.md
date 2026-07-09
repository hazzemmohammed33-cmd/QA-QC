---
name: revit-addin-testing-release
description: Use when verifying, smoke testing, packaging, installing, releasing, or debugging deployment issues for Autodesk Revit add-ins, including .addin manifests, Revit version builds, WebView2 runtime, installers, logs, sample models, and release readiness.
---

# Revit Add-in Testing Release

## Overview

Release Revit add-ins with evidence: repeatable tests, known Revit versions, valid manifests, clean packaging, and a rollback path. "It worked on my machine" is not a release criterion.

## Required Workflow

1. Identify supported Revit versions and target frameworks.
2. Run core unit tests outside Revit.
3. Run manual smoke tests in each supported Revit version using [manual-test-matrix.md](references/manual-test-matrix.md).
4. Validate `.addin` manifest and install paths.
5. Package binaries, web assets, configuration files, templates, and runtime checks.
6. Review [release-checklist.md](references/release-checklist.md).
7. Write release notes with known limitations and rollback steps.

## Version Rules

- Build separate outputs per Revit major version when API references or target frameworks differ.
- Treat Revit 2024 and older as .NET Framework-era unless the project proves otherwise.
- Treat Revit 2025/2026 as modern .NET builds and verify references accordingly.
- Do not copy `RevitAPI.dll` or `RevitAPIUI.dll` into release output unless a packaging strategy explicitly requires it.
- Keep `.addin` manifests version-specific.

Read [revit-versioning.md](references/revit-versioning.md) before setting build targets.

## Release Evidence

Before saying the add-in is ready, produce:

```text
Supported Revit versions:
Build configuration:
Unit test command and result:
Manual smoke test models:
Install path tested:
Manifest path tested:
Startup result:
Primary workflow result:
Failure/edge-case tests:
Known limitations:
Rollback steps:
```

## Minimum Smoke Tests

- Revit starts without add-in load errors.
- Ribbon button appears in the correct tab/panel.
- Command is hidden or disabled when no active document is valid.
- Main command opens UI or runs action.
- Feature handles empty/wrong selection.
- Feature handles missing parameters.
- Feature handles read-only or uneditable elements.
- Transactions create a sensible undo item.
- Logs are written for failures.
- Uninstall or disabling the `.addin` file works.

## Scripts

- Use `scripts/generate-addin-manifest.ps1` to create a basic `.addin` manifest.
- Use `scripts/package-release.ps1` to assemble release files in dry-run or execute mode.

## Common Mistakes

| Mistake | Fix |
|---|---|
| Testing only in Debug | Test Release output |
| Testing only one Revit version | Use a version matrix |
| Manifest points to local bin path | Generate/copy manifest for install folder |
| Missing WebView2 runtime check | Add startup/runtime check |
| No sample model | Keep a predictable smoke-test RVT |
| Revit API DLL copied accidentally | Mark references/copy behavior intentionally |
| No rollback | Document disabling/removing `.addin` |

## Required Output

When this skill is used, return:

1. Test matrix.
2. Release checklist.
3. Packaging plan.
4. Manifest/install plan.
5. Manual smoke test script.
6. Known risks.
7. Release or no-release verdict.
