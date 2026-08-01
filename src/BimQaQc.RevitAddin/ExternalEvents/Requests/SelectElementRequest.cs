using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.RevitServices;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class SelectElementRequest : IRevitRequest
    {
        public SelectElementRequest(long elementId)
        {
            ElementId = elementId;
        }

        public string Name => "SelectElement";

        public long ElementId { get; }

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var id = new ElementId(ElementId);
            var result = new ElementNavigator().SelectElement(uiapp.ActiveUIDocument, id);
            sendResponse(result.Success
                ? RevitRequestResponse.Completed(Name, "Element selected. Use Zoom to bring it into view if it is not visible.", ElementId)
                : RevitRequestResponse.Failed(Name, result.Message ?? "This element no longer exists in the model.", ElementId));
        }
    }
}
