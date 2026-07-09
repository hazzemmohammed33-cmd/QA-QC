using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.Core.Contracts;

namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class ElementNavigator
    {
        public OperationResult SelectElement(UIDocument uidoc, ElementId elementId)
        {
            var guard = ResolveElement(uidoc, elementId);
            if (!guard.Success)
            {
                return OperationResult.Fail(guard.Message ?? "This element no longer exists in the model.");
            }

            uidoc.Selection.SetElementIds(new List<ElementId> { elementId });
            return OperationResult.Ok();
        }

        public OperationResult ZoomToElement(UIDocument uidoc, ElementId elementId)
        {
            var guard = ResolveElement(uidoc, elementId);
            if (!guard.Success)
            {
                return OperationResult.Fail(guard.Message ?? "This element no longer exists in the model.");
            }

            uidoc.ShowElements(elementId);
            return OperationResult.Ok();
        }

        private static OperationResult<Element> ResolveElement(UIDocument uidoc, ElementId elementId)
        {
            var doc = uidoc?.Document;
            if (doc == null || elementId == null || elementId == ElementId.InvalidElementId)
            {
                return OperationResult<Element>.Fail("This element no longer exists in the model.");
            }

            var element = doc.GetElement(elementId);
            return element == null
                ? OperationResult<Element>.Fail("This element no longer exists in the model.")
                : OperationResult<Element>.Ok(element);
        }
    }
}
