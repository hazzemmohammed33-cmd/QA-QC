using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.RevitServices;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class ZoomToElementRequest : IRevitRequest
    {
        public ZoomToElementRequest(long elementId)
        {
            ElementId = elementId;
        }

        public string Name => "ZoomToElement";

        public long ElementId { get; }

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var id = new ElementId(ElementId);
            var result = new ElementNavigator().ZoomToElement(uiapp.ActiveUIDocument, id);
            sendResponse(result.Success
                ? RevitRequestResponse.Completed(Name, "Element zoomed in the active view.", ElementId)
                : RevitRequestResponse.Failed(Name, result.Message ?? "This element no longer exists in the model.", ElementId));
        }
    }
}
