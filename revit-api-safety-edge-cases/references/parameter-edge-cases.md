# Parameter Edge Cases

## Lookup Rules

- Prefer built-in parameter IDs or known shared parameter GUIDs over localized names.
- If using `LookupParameter`, handle null and duplicate display names.
- Decide instance parameter vs type parameter before reading.
- If type fallback is supported, record whether value came from instance or type.

## Read Rules

Check:

- Parameter exists.
- `StorageType` is expected.
- Value has not been defaulted by display formatting.
- Numeric values use correct units.
- Empty strings are trimmed before validation.
- Element type parameters are read from `doc.GetElement(element.GetTypeId())`.

## Write Rules

Before calling `Set`:

- Parameter exists.
- Parameter is not read-only.
- Document is modifiable inside a valid transaction.
- Value type matches `StorageType`.
- Unit conversion is explicit for doubles.
- User has confirmed the change when data may be overwritten.

## Common Parameter Failure Modes

| Failure | Cause | Guard |
|---|---|---|
| Null parameter | Missing binding/category mismatch | Check and report missing binding |
| Wrong value | Instance/type confusion | Define lookup order |
| Exception on set | Read-only or wrong storage | Check `IsReadOnly` and `StorageType` |
| Bad units | Display unit/internal unit mismatch | Convert explicitly |
| Wrong language | Localized parameter name | Prefer GUID/built-in |

