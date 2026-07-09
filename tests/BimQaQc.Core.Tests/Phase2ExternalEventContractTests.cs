using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase2ExternalEventContractTests
    {
        [Fact]
        public void Phase2SafetyMatrix_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-2-external-event-safety.md");

            File.Exists(path).Should().BeTrue();

            var text = File.ReadAllText(path);
            text.Should().Contain("No active project document");
            text.Should().Contain("Duplicate scan request queued");
            text.Should().Contain("Selected element deleted after scan/list");
        }

        [Fact]
        public void ExternalEventBridgeFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "IRevitRequest.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitRequestDispatcher.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitExternalEventHandler.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitRequestGuards.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitRequestResponse.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "RunScanRequest.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "SelectElementRequest.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ZoomToElementRequest.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ApplyFixRequest.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ExportReportRequest.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void ExternalEventBridge_UsesRequiredSafetyPatterns()
        {
            var dispatcher = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitRequestDispatcher.cs"));
            dispatcher.Should().Contain("ExternalEvent");
            dispatcher.Should().Contain("Raise()");
            dispatcher.Should().Contain("LongRunningRequestNames");
            dispatcher.Should().Contain("TryDequeue");

            var handler = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "ExternalEvents", "RevitExternalEventHandler.cs"));
            handler.Should().Contain("IExternalEventHandler");
            handler.Should().Contain("try");
            handler.Should().Contain("catch");
            handler.Should().Contain("RequireActiveProjectDocument");
            handler.Should().Contain("MarkCompleted");

            var requestInterface = File.ReadAllText(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "ExternalEvents", "IRevitRequest.cs"));
            requestInterface.Should().Contain("string Name");
            requestInterface.Should().Contain("void Execute(UIApplication uiapp, Action<object> sendResponse)");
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
