---
name: revit-wpf-webview2-ui
description: Use when designing, implementing, or reviewing Autodesk Revit add-in interfaces using WPF, MVVM, DockablePane, modeless windows, Microsoft WebView2, React/TypeScript, native-web messaging, progress UI, or ExternalEvent-driven actions.
---

# Revit WPF WebView2 UI

## Overview

Build Revit UI as a desktop tool: compact, predictable, and safe. WPF hosts the native shell, WebView2 can host a modern web UI, and all Revit API operations must pass through `ExternalEvent`.

## Required Workflow

1. Decide UI surface: modal dialog, modeless WPF window, or dockable pane.
2. Use MVVM for WPF state and commands.
3. If WebView2 is used, define message contracts before coding.
4. Route every Revit API action through an `ExternalEvent` request dispatcher.
5. Design progress, cancellation, stale-data, and error states.
6. Review with [ui-quality-checklist.md](references/ui-quality-checklist.md).

## Architecture

```text
Revit Ribbon / ExternalCommand
  -> WPF Shell or DockablePane
  -> ViewModel
  -> WebView2 Host
  -> JSON Message Bridge
  -> RevitRequestDispatcher
  -> ExternalEvent
  -> Revit API Services
  -> UI response message
```

## MVVM Rules

- Keep WPF code-behind limited to control initialization and WebView2 lifecycle.
- Put UI state in ViewModels.
- Use commands for user actions.
- Keep Revit API calls out of ViewModels unless the ViewModel only enqueues a request.
- Treat WebView2 as a view, not as the application brain.
- Keep native message contracts in shared/versioned files.

Read [mvvm-webview2-bridge.md](references/mvvm-webview2-bridge.md) for the detailed pattern.

## WebView2 Bridge Rules

- Use `window.chrome.webview.postMessage` from web to host.
- Use `CoreWebView2.PostWebMessageAsJson` from host to web.
- Validate message type and payload.
- Never expose arbitrary host objects to JavaScript unless there is a strong reason.
- Never call Revit API directly from WebView2 event handlers.
- Send errors as structured UI messages, not raw exception text.

Read [external-event-message-contracts.md](references/external-event-message-contracts.md) before implementing requests.

## UI Product Rules

- Build the actual tool screen first, not a landing page.
- Use dense but readable layouts for Revit professionals.
- Use tables, filters, status badges, progress bars, split panes, and action toolbars.
- Avoid decorative cards, oversized hero sections, gradients, and marketing copy.
- Use clear empty, loading, error, partial success, and cancelled states.
- Use icon buttons for common actions: run, export, select, zoom, isolate, settings.
- Keep text inside controls short and non-overlapping at docked panel sizes.

## Required States

Every WebView2/WPF Revit tool must handle:

- No active document.
- Unsupported document type.
- Scan/action running.
- User cancellation.
- Partial success.
- Stale element or deleted element.
- Revit API error.
- WebView2 initialization failure.
- Web asset load failure.

## Output Shape

When this skill is used, return:

1. UI surface decision.
2. WPF MVVM structure.
3. WebView2 message contracts.
4. ExternalEvent request types.
5. Screen/state design.
6. Error and progress handling.
7. UI verification checklist.

## Common Mistakes

| Mistake | Fix |
|---|---|
| Revit API called from WebView2 event | Enqueue request and raise `ExternalEvent` |
| Code-behind owns all UI logic | Move state to ViewModel |
| Web UI sends untyped strings | Use typed message contracts |
| Long operation freezes Revit | Batch, progress, cancellation |
| UI assumes selected element still exists | Refresh element at action time |
| Error shown as stack trace | Show user action plus log technical detail |

## Assets

- Use [native-messages.ts](assets/native-messages.ts) as a starting point for WebView2 message contracts.
