# Parameter Contracts

Create a parameter contract before reading or writing model data.

## Parameter Table

| Parameter | Identity | Binding | Categories | Instance/Type | Direction | Required | Conversion | Missing behavior |
|---|---|---|---|---|---|---|---|---|
| Mark | BuiltInParameter.ALL_MODEL_MARK | Built-in | Doors | Instance | Read/Write | Yes | Text trim | Report missing value |
| Fire Rating | Shared GUID or agreed name | Shared/project | Doors, Walls | InstanceThenType | Read | Optional | Text trim | Leave blank |

## Identity Priority

1. Built-in parameter ID.
2. Shared parameter GUID.
3. Project/company parameter name plus binding definition.
4. Display name only as a documented fallback.

## Read Decisions

- Instance only, type only, or instance then type.
- Whether empty string, whitespace, zero, or "N/A" counts as missing.
- Whether values should be formatted for users or kept raw for processing.
- Whether linked model values are included.

## Write Decisions

- Whether write is allowed.
- Whether preview is required.
- Whether read-only parameters are skipped or stop the operation.
- Whether missing bindings are created, reported, or ignored.
- Whether type parameters can be modified from selected instances.

## Unit Decisions

- Revit internal values and user-facing units must be explicitly converted.
- Store external exported values with unit labels or documented column units.
- Never infer metric/imperial from project name.

