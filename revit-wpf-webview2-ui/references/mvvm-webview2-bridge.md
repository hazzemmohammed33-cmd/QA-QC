# MVVM and WebView2 Bridge Pattern

## WPF Shell Responsibilities

- Register and show dockable pane or modeless window.
- Own WebView2 initialization.
- Load local web assets.
- Register `WebMessageReceived`.
- Post UI messages back to WebView2.
- Hold a ViewModel for state visible to WPF.

## ViewModel Responsibilities

- Track active configuration, operation state, selected record, and user-facing errors.
- Expose WPF commands.
- Delegate Revit work to a dispatcher.
- Never directly modify Revit model objects.

## Recommended Files

```text
UI/
  QaPanel.xaml
  QaPanel.xaml.cs
  QaPanelViewModel.cs
  WebViewBridge.cs
ExternalEvents/
  IRevitRequest.cs
  RevitRequestDispatcher.cs
  RevitExternalEventHandler.cs
  Requests/
    RunOperationRequest.cs
    SelectElementRequest.cs
    ZoomToElementRequest.cs
    ApplyFixRequest.cs
```

## Bridge Contract

```csharp
public sealed class WebViewBridge
{
    public void HandleWebMessage(string json)
    {
        // Parse command, validate payload, enqueue request, or update UI state.
    }

    public void PostMessage(UiMessage message)
    {
        // Serialize message and call CoreWebView2.PostWebMessageAsJson.
    }
}
```

## Error Handling

Host-to-web errors should include:

```json
{
  "type": "Error",
  "payload": {
    "code": "NoActiveDocument",
    "message": "Open a project before running this tool.",
    "recoverable": true
  }
}
```
