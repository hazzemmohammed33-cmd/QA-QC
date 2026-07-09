using System;
using Autodesk.Revit.UI;

namespace BimQaQc.RevitAddin.ExternalEvents
{
    public interface IRevitRequest
    {
        string Name { get; }

        void Execute(UIApplication uiapp, Action<object> sendResponse);
    }
}
