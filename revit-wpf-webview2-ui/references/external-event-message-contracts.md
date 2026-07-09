# ExternalEvent Message Contracts

## Rule

Every action that reads or writes Revit model data from modeless UI must become a request handled by `IExternalEventHandler.Execute`.

## Request Interface

```csharp
public interface IRevitRequest
{
    string Name { get; }
    void Execute(UIApplication uiapp, IUiMessageSink messages);
}
```

## Dispatcher

```csharp
public sealed class RevitRequestDispatcher
{
    private readonly Queue<IRevitRequest> _requests = new();
    private readonly ExternalEvent _externalEvent;

    public void Enqueue(IRevitRequest request)
    {
        _requests.Enqueue(request);
        _externalEvent.Raise();
    }

    public bool TryDequeue(out IRevitRequest? request)
    {
        if (_requests.Count == 0)
        {
            request = null;
            return false;
        }

        request = _requests.Dequeue();
        return true;
    }
}
```

## Message Types

Web to native:

```json
{ "type": "RunOperation", "payload": { "configurationId": "default", "scope": "WholeModel" } }
{ "type": "SelectElement", "payload": { "elementId": 12345 } }
{ "type": "ZoomToElement", "payload": { "elementId": 12345 } }
{ "type": "ExportReport", "payload": { "format": "Html" } }
```

Native to web:

```json
{ "type": "OperationProgress", "payload": { "completed": 100, "total": 500, "label": "Processing doors" } }
{ "type": "OperationCompleted", "payload": { "processedCount": 500, "changedCount": 42 } }
{ "type": "ActionFailed", "payload": { "message": "The element no longer exists.", "recoverable": true } }
```

## Safety Checks

- Validate `type`.
- Validate payload schema.
- Reject commands not allowed in current state.
- Disable duplicate long-running actions.
- Cancel only at safe boundaries between Revit API batches.
