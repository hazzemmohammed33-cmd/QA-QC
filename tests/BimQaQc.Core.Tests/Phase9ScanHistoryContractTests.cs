using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase9ScanHistoryContractTests
    {
        [Fact]
        public void Phase9ScanHistoryContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-9-scan-history-contract.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Scan History & Before/After Tracking");
            text.Should().Contain("Data direction: sync/read");
            text.Should().Contain("Matching key: QaIssue.Fingerprint");
            text.Should().Contain("%AppData%\\BimQaQc\\History\\{ProjectGUID}\\");
            text.Should().Contain("Repository Pattern");
        }

        [Fact]
        public void Phase9Files_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.Infrastructure", "Persistence", "JsonFileStore.cs"),
                Path.Combine("src", "BimQaQc.Infrastructure", "Persistence", "ScanHistoryRepository.cs"),
                Path.Combine("src", "BimQaQc.Infrastructure", "Persistence", "IssueStatusRepository.cs"),
                Path.Combine("src", "BimQaQc.Core", "History", "ScanComparisonResult.cs"),
                Path.Combine("src", "BimQaQc.Core", "History", "ScanComparisonService.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void DashboardViewModel_WiresHistoryComparisonAndPersistence()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");

            text.Should().Contain("ScanComparisonResult");
            text.Should().Contain("ScanComparisonService");
            text.Should().Contain("PreviousIssueCount");
            text.Should().Contain("CurrentIssueCount");
            text.Should().Contain("FixedCount");
            text.Should().Contain("NewCount");
            text.Should().Contain("RemainingCount");
            text.Should().Contain("ScoreDelta");
        }

        [Fact]
        public void DashboardView_ShowsScanComparisonPanel()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");

            text.Should().Contain("Text=\"Scan Comparison\"");
            text.Should().NotContain("Text=\"Before / After\"");
            text.Should().Contain("PreviousIssueCount");
            text.Should().Contain("CurrentIssueCount");
            text.Should().Contain("FixedCount");
            text.Should().Contain("NewCount");
            text.Should().Contain("RemainingCount");
            text.Should().Contain("ScoreDelta");
        }

        [Fact]
        public void RunScanRequest_SendsProjectIdentityForHistoryStorage()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "RunScanRequest.cs");

            text.Should().Contain("projectGuid");
            text.Should().Contain("projectName");
            text.Should().Contain("fileName");
            text.Should().Contain("revitVersion");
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
