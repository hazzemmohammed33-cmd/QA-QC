using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.RevitServices;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class IsolateElementRequest : IRevitRequest
    {
        private readonly long _elementId;

        public IsolateElementRequest(long elementId)
        {
            _elementId = elementId;
        }

        public string Name => "IsolateElement";

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var id = new ElementId(_elementId);
            var result = new ElementNavigator().IsolateElement(uiapp.ActiveUIDocument, id);
            sendResponse(result.Success
                ? RevitRequestResponse.Completed(Name, "Element isolated in the active view.", _elementId)
                : RevitRequestResponse.Failed(Name, result.Message ?? "Could not isolate the element.", _elementId));
        }
    }
}
