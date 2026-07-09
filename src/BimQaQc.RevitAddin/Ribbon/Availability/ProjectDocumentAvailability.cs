using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BimQaQc.RevitAddin.Ribbon.Availability
{
    public sealed class ProjectDocumentAvailability : IExternalCommandAvailability
    {
        public bool IsCommandAvailable(UIApplication applicationData, CategorySet selectedCategories)
        {
            var doc = applicationData?.ActiveUIDocument?.Document;
            return doc != null && !doc.IsFamilyDocument;
        }
    }
}
