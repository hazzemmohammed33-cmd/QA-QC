using Autodesk.Revit.DB;
using BimQaQc.Core.Contracts;
using BimQaQc.Infrastructure.Persistence;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class RevitDocumentContext
    {
        private RevitDocumentContext(Document document)
        {
            Document = document;
            ProjectName = ResolveProjectName(document);
            FilePath = document.PathName ?? string.Empty;
            FileName = string.IsNullOrWhiteSpace(document.PathName)
                ? ResolveModelName(document, ProjectName)
                : System.IO.Path.GetFileName(document.PathName);
            var projectInformationUniqueId = document.ProjectInformation?.UniqueId;
            ProjectGuid = ProjectHistoryKey.Create(
                FilePath,
                projectInformationUniqueId,
                ProjectName,
                FileName,
                RuntimeHelpers.GetHashCode(document).ToString(CultureInfo.InvariantCulture));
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

        private static string ResolveProjectName(Document document)
        {
            var projectInformationName = document.ProjectInformation?.Name;
            if (!string.IsNullOrWhiteSpace(projectInformationName) && !IsPlaceholderProjectName(projectInformationName!))
            {
                return projectInformationName!;
            }

            if (!string.IsNullOrWhiteSpace(document.Title) && !IsPlaceholderProjectName(document.Title))
            {
                return document.Title;
            }

            if (!string.IsNullOrWhiteSpace(document.PathName))
            {
                return System.IO.Path.GetFileNameWithoutExtension(document.PathName);
            }

            return "Untitled Project";
        }

        private static bool IsPlaceholderProjectName(string projectName)
        {
            return string.Equals(projectName.Trim(), "Project Name", System.StringComparison.OrdinalIgnoreCase);
        }

        private static string ResolveModelName(Document document, string projectName)
        {
            if (!string.IsNullOrWhiteSpace(document.Title) &&
                !string.Equals(document.Title, projectName, System.StringComparison.OrdinalIgnoreCase))
            {
                return document.Title;
            }

            return "Unsaved Model";
        }
    }
}
