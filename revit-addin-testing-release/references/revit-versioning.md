# Revit Versioning Guidance

## Build Strategy

Use one output per Revit major version when:

- Revit API references differ.
- Target frameworks differ.
- APIs used are version-specific.
- Installer paths differ.

## Typical Targets

| Revit version | Typical add-in target |
|---|---|
| 2024 and older | .NET Framework 4.8 style builds |
| 2025 | .NET 8 Windows build |
| 2026 | .NET 8 Windows build |

Verify against the exact Autodesk documentation and installed Revit API references for the version being targeted.

## Manifest Paths

User-specific:

```text
%AppData%\Autodesk\Revit\Addins\<version>\
```

All users:

```text
%ProgramData%\Autodesk\Revit\Addins\<version>\
```

Use user-specific installation for internal tools unless IT deployment requires all-users install.

## Dependency Rules

- Avoid binding unrelated UI or web dependencies directly into core logic.
- Keep Revit-version-specific code near the Revit adapter layer.
- Do not let version conditionals spread through the whole codebase.
- Use separate csproj configurations if needed.

