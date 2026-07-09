using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase5RevitCollectionContractTests
    {
        [Fact]
        public void Phase5SafetyContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-5-revit-collection-safety.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Batch processing");
            text.Should().Contain("Instance/type behavior");
            text.Should().Contain("No transaction");
        }

        [Fact]
        public void RevitServiceFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "RevitServices", "ElementSnapshotCollector.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "RevitServices", "ParameterReader.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "RevitServices", "RevitDocumentContext.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "RevitServices", "ElementNavigator.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "RevitServices", "ElementCollectionProgress.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void ElementSnapshotCollector_UsesNativeFiltersBatchingProgressAndCancellation()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ElementSnapshotCollector.cs");

            text.Should().Contain("FilteredElementCollector");
            text.Should().Contain("ElementMulticategoryFilter");
            text.Should().Contain("const int BatchSize = 500");
            text.Should().Contain("CancellationToken");
            text.Should().Contain("ThrowIfCancellationRequested");
            text.Should().Contain("onProgress");
            text.Should().Contain("ParameterReader");
            text.Should().Contain("ElementSnapshot");
            text.Should().Contain("GetTypeId()");
        }

        [Fact]
        public void ParameterReader_HandlesStorageTypesAndTypeFallback()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ParameterReader.cs");

            text.Should().Contain("StorageType.String");
            text.Should().Contain("StorageType.Integer");
            text.Should().Contain("StorageType.Double");
            text.Should().Contain("StorageType.ElementId");
            text.Should().Contain("LookupParameter");
            text.Should().Contain("ReadInstanceThenType");
            text.Should().Contain("doc.GetElement(element.GetTypeId())");
            text.Should().Contain("Trim()");
        }

        [Fact]
        public void RunScanRequest_UsesCollectorAndRuleEngine()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "RunScanRequest.cs");

            text.Should().Contain("ElementSnapshotCollector");
            text.Should().Contain("ProfileLoader");
            text.Should().Contain("RuleEngine");
            text.Should().Contain("ScanOptions");
            text.Should().Contain("OperationProgress");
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
