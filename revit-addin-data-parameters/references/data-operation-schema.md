# Data Operation Schema

Use this schema for add-ins that read, write, import, export, synchronize, validate, rename, or generate Revit data.

```json
{
  "id": "door-mark-export",
  "name": "Door Mark Export",
  "operationType": "Export",
  "scope": {
    "categories": ["Doors"],
    "includeTypes": false,
    "includeInstances": true,
    "includeLinkedModels": false
  },
  "matching": {
    "key": "UniqueId",
    "fallbackKeys": ["ElementId", "Mark"],
    "allowDuplicates": false
  },
  "fields": [
    {
      "name": "Mark",
      "parameterIdentity": "BuiltInParameter.ALL_MODEL_MARK",
      "source": "Instance",
      "required": true,
      "direction": "ReadWrite",
      "conversion": "TrimText"
    }
  ],
  "conflicts": {
    "onMissingElement": "SkipAndReport",
    "onMissingParameter": "SkipFieldAndReport",
    "onReadOnlyParameter": "SkipFieldAndReport",
    "onDuplicateKey": "StopOperation"
  },
  "preview": {
    "requiredBeforeWrite": true,
    "showOldAndNewValues": true
  }
}
```

## Operation Types

| Type | Description |
|---|---|
| `Read` | Read model data into DTOs |
| `Write` | Update model values |
| `Export` | Save model data to file |
| `Import` | Read external file and map to model |
| `Sync` | Two-way or repeated import/export workflow |
| `Rename` | Change model object names |
| `Generate` | Create derived values or objects |
| `Validate` | Check data without modifying model |

## Conflict Behaviors

- `SkipAndReport`
- `StopOperation`
- `UseDefault`
- `AskUser`
- `CreateMissing`
- `KeepExisting`
- `OverwriteWithPreview`

