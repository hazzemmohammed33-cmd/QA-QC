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

            uidoc.Selection.SetElementIds(new List<ElementId> { elementId });

            try
            {
                uidoc.ShowElements(elementId);
                return OperationResult.Ok();
            }
            catch (Autodesk.Revit.Exceptions.InvalidOperationException)
            {
                return OperationResult.Fail("Element selected, but it cannot be shown in the current view. It may be hidden, view-specific, or outside the active view range; try opening a 3D view or a relevant plan view.");
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                return OperationResult.Fail("Element selected, but it cannot be shown in the current view. It may be hidden, view-specific, or outside the active view range; try opening a 3D view or a relevant plan view.");
            }
        }

        public OperationResult IsolateElement(UIDocument uidoc, ElementId elementId)
        {
            var guard = ResolveElement(uidoc, elementId);
            if (!guard.Success)
            {
                return OperationResult.Fail(guard.Message ?? "This element no longer exists in the model.");
            }

            var doc = uidoc.Document;
            var view = uidoc.ActiveView;
            if (view == null)
            {
                return OperationResult.Fail("Open a model view before isolating an issue element.");
            }

            try
            {
                uidoc.Selection.SetElementIds(new List<ElementId> { elementId });
                using (var transaction = new Transaction(doc, "Isolate QA/QC issue element"))
                {
                    transaction.Start();
                    view.IsolateElementsTemporary(new List<ElementId> { elementId });
                    transaction.Commit();
                }

                return OperationResult.Ok();
            }
            catch (Autodesk.Revit.Exceptions.InvalidOperationException)
            {
                return OperationResult.Fail("Element selected, but it cannot be isolated in the current view. Try opening a 3D view or a relevant plan view.");
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                return OperationResult.Fail("Element selected, but it cannot be isolated in the current view. Try opening a 3D view or a relevant plan view.");
            }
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
