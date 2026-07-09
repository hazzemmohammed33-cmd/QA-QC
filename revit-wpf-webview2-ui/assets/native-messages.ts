export type NativeCommand =
  | { type: "RunOperation"; payload: RunOperationPayload }
  | { type: "CancelOperation"; payload: Record<string, never> }
  | { type: "SelectElement"; payload: { elementId: number } }
  | { type: "ZoomToElement"; payload: { elementId: number } }
  | { type: "IsolateElement"; payload: { elementId: number } }
  | { type: "ApplyChanges"; payload: { recordIds: string[] } }
  | { type: "ExportData"; payload: ExportDataPayload };

export type RunOperationPayload = {
  configurationId: string;
  scope: "WholeModel" | "CurrentView" | "Selection" | "Categories";
  categories: string[];
};

export type ExportDataPayload = {
  format: "Csv" | "Json" | "Html";
  includeSkipped: boolean;
};

export type UiMessage =
  | { type: "OperationProgress"; payload: { completed: number; total: number; label: string } }
  | { type: "OperationCompleted"; payload: { processedCount: number; changedCount: number } }
  | { type: "ActionCompleted"; payload: { message: string } }
  | { type: "ActionFailed"; payload: { code: string; message: string; recoverable: boolean } };
