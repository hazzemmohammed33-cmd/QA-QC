using System;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.ExternalEvents;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class ExportReportRequest : IRevitRequest
    {
        public ExportReportRequest(string format, string? outputPath = null)
        {
            Format = format;
            OutputPath = outputPath;
        }

        public string Name => "ExportReport";

        public string Format { get; }

        public string? OutputPath { get; }

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            sendResponse(RevitRequestResponse.Failed(Name, "Report export is not available in this phase."));
        }
    }
}
