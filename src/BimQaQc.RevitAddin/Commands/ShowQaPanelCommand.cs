using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.Diagnostics;
using BimQaQc.RevitAddin.RevitServices;
using BimQaQc.RevitAddin.UI;

namespace BimQaQc.RevitAddin.Commands
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]
    public sealed class ShowQaPanelCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            var uiapp = commandData?.Application;
            var uidoc = uiapp?.ActiveUIDocument;
            var doc = uidoc?.Document;

            if (uiapp == null || doc == null)
            {
                message = "Open a project before opening BIM QA/QC Inspector.";
                return Result.Cancelled;
            }

            if (doc.IsFamilyDocument)
            {
                message = "BIM QA/QC Inspector works only in project documents.";
                return Result.Cancelled;
            }

            try
            {
                var context = RevitDocumentContext.Create(doc);
                if (!context.Success)
                {
                    message = context.Message ?? "Open a project before opening BIM QA/QC Inspector.";
                    return Result.Cancelled;
                }

                InspectorWindowHost.ShowOrActivate(
                    uiapp.MainWindowHandle,
                    context.Value!.ProjectName,
                    context.Value!.FileName,
                    context.Value!.ProjectGuid);
                return Result.Succeeded;
            }
            catch (Exception exception)
            {
                AddinLogger.LogException("Open Inspector failed.", exception);
                message = "BIM QA/QC Inspector failed to open. See %AppData%\\BimQaQc\\Logs\\addin.log for details.";
                return Result.Failed;
            }
        }
    }
}
