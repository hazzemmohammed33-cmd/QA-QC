using Autodesk.Revit.DB;
using BimQaQc.Core.Contracts;

namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class RevitDocumentContext
    {
        private RevitDocumentContext(Document document)
        {
            Document = document;
            ProjectName = string.IsNullOrWhiteSpace(document.Title) ? "Untitled Project" : document.Title;
            FilePath = document.PathName ?? string.Empty;
            FileName = string.IsNullOrWhiteSpace(document.PathName)
                ? ProjectName
                : System.IO.Path.GetFileName(document.PathName);
            var projectInformationUniqueId = document.ProjectInformation?.UniqueId;
            ProjectGuid = string.IsNullOrWhiteSpace(projectInformationUniqueId)
                ? ProjectName
                : projectInformationUniqueId!;
            RevitVersion = document.Application?.VersionNumber ?? string.Empty;
            IsWorkshared = document.IsWorkshared;
        }

        public Document Document { get; }

        public string ProjectName { get; }

        public string FilePath { get; }

        public string FileName { get; }

        public string ProjectGuid { get; }

        public string RevitVersion { get; }

        public bool IsWorkshared { get; }

        public static OperationResult<RevitDocumentContext> Create(Document document)
        {
            if (document == null)
            {
                return OperationResult<RevitDocumentContext>.Fail("Open a project before running this tool.");
            }

            if (document.IsFamilyDocument)
            {
                return OperationResult<RevitDocumentContext>.Fail("This tool works only in project documents.");
            }

            return OperationResult<RevitDocumentContext>.Ok(new RevitDocumentContext(document));
        }
    }
}
