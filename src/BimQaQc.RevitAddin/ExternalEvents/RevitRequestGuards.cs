using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.Core.Contracts;

namespace BimQaQc.RevitAddin.ExternalEvents
{
    public static class RevitRequestGuards
    {
        public static OperationResult<Document> RequireActiveProjectDocument(UIApplication uiapp)
        {
            var uidoc = uiapp?.ActiveUIDocument;
            if (uidoc == null)
            {
                return OperationResult<Document>.Fail("Open a project before running this tool.");
            }

            var doc = uidoc.Document;
            if (doc == null)
            {
                return OperationResult<Document>.Fail("Open a project before running this tool.");
            }

            if (doc.IsFamilyDocument)
            {
                return OperationResult<Document>.Fail("This tool works only in project documents.");
            }

            return OperationResult<Document>.Ok(doc);
        }
    }
}
