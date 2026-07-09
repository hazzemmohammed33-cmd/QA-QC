using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase11SafeAutoFixContractTests
    {
        [Fact]
        public void Phase11SafeAutoFixContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-11-safe-auto-fix-contract.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Safe Auto-Fix");
            text.Should().Contain("Data direction: write");
            text.Should().Contain("preview.requiredBeforeWrite = true");
            text.Should().Contain("TransactionGroup(\"BIM QA/QC Auto-Fix\")");
            text.Should().Contain("Safe Write Workflow");
            text.Should().Contain("read-only params");
            text.Should().Contain("deleted elements");
            text.Should().Contain("partial failures");
        }

        [Fact]
        public void Phase11Files_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.Core", "Fixes", "IFixProvider.cs"),
                Path.Combine("src", "BimQaQc.Core", "Fixes", "FixPreview.cs"),
                Path.Combine("src", "BimQaQc.Core", "Fixes", "FixResult.cs"),
                Path.Combine("src", "BimQaQc.Core", "Fixes", "TrimSpacesFixProvider.cs"),
                Path.Combine("src", "BimQaQc.Core", "Fixes", "CasingFixProvider.cs"),
                Path.Combine("src", "BimQaQc.Core", "Fixes", "DefaultValueFixProvider.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "FixPreviewDialog.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "FixPreviewDialog.xaml.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void ApplyFixRequest_UsesSafeTransactionAndParameterWriteGuards()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ApplyFixRequest.cs");

            text.Should().Contain("IReadOnlyCollection<FixPreview>");
            text.Should().Contain("RequireProjectDocument");
            text.Should().Contain("TransactionGroup");
            text.Should().Contain("BIM QA/QC Auto-Fix");
            text.Should().Contain("Document.GetElement");
            text.Should().Contain("IsReadOnly");
            text.Should().Contain("StorageType.String");
            text.Should().Contain("Parameter.Set");
            text.Should().Contain("TransactionStatus.Committed");
            text.Should().Contain("successCount");
            text.Should().Contain("skippedCount");
            text.Should().Contain("failedCount");
        }

        [Fact]
        public void FixPreviewDialog_ShowsPreviewAndExplicitModelWriteWarning()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "FixPreviewDialog.xaml");

            text.Should().Contain("These changes will modify the Revit model. You can undo using Revit's Undo command.");
            text.Should().Contain("OldValue");
            text.Should().Contain("NewValue");
            text.Should().Contain("Confirm");
            text.Should().Contain("Cancel");
        }

        private static string Read(params string[] pathParts)
        {
            return File.ReadAllText(Path.Combine(new[] { RepositoryRoot }.Concat(pathParts).ToArray()));
        }

        private static string RepositoryRoot
        {
            get
            {
                var directory = new DirectoryInfo(Directory.GetCurrentDirectory());

                while (directory != null && !File.Exists(Path.Combine(directory.FullName, "implementation_plan.md")))
                {
                    directory = directory.Parent;
                }

                directory.Should().NotBeNull("the test should run under the repository tree");
                return directory!.FullName;
            }
        }
    }
}
