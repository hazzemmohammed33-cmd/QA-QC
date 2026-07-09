using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase8ReportExportContractTests
    {
        [Fact]
        public void Phase8ReportExportContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-8-report-export-contract.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Report Export");
            text.Should().Contain("Data direction: export");
            text.Should().Contain("External data destination: CSV or self-contained HTML file");
            text.Should().Contain("Writer/Strategy Pattern");
            text.Should().Contain("Preview required: no");
        }

        [Fact]
        public void ReportInfrastructureFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.Core", "Reports", "ReportModel.cs"),
                Path.Combine("src", "BimQaQc.Core", "Reports", "ReportSection.cs"),
                Path.Combine("src", "BimQaQc.Core", "Reports", "CsvReportWriter.cs"),
                Path.Combine("src", "BimQaQc.Core", "Reports", "HtmlReportWriter.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void CoreProject_ReferencesCsvHelperForCsvWriterStrategy()
        {
            var projectText = Read("src", "BimQaQc.Core", "BimQaQc.Core.csproj");

            projectText.Should().Contain("CsvHelper");
        }

        [Fact]
        public void MainViewModel_ExposesExportReportCommandAndFormatSelection()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");

            text.Should().Contain("ExportReportCommand");
            text.Should().Contain("SelectedReportFormat");
            text.Should().Contain("CsvReportWriter");
            text.Should().Contain("HtmlReportWriter");
            text.Should().Contain("SaveFileDialog");
            text.Should().Contain("Process.Start");
        }

        [Fact]
        public void Ui_ExposesCsvAndHtmlExportActions()
        {
            var issuesView = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml");
            var dashboardView = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");

            (issuesView + dashboardView).Should().Contain("ExportReportCommand");
            (issuesView + dashboardView).Should().Contain("CSV");
            (issuesView + dashboardView).Should().Contain("HTML");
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
