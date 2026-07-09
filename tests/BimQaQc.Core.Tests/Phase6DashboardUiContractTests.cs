using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase6DashboardUiContractTests
    {
        [Fact]
        public void Phase6DashboardContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-6-dashboard-ui-contract.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Scan Results Dashboard UI");
            text.Should().Contain("UI surface: Modeless WPF dashboard view");
            text.Should().Contain("States: NoDocument, Ready, Scanning, Results, Error");
            text.Should().Contain("ExternalEvent needs: RunScanRequest through RevitRequestDispatcher");
        }

        [Fact]
        public void DashboardUiFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "Controls", "ScoreCard.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "Controls", "SeverityBadge.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "Controls", "ProgressPanel.xaml")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void DashboardViewModel_ExposesRequiredBindingsCommandsAndStates()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");

            text.Should().Contain("ScanResult");
            text.Should().Contain("ModelHealthScore");
            text.Should().Contain("QaProfile");
            text.Should().Contain("RunScanCommand");
            text.Should().Contain("CancelScanCommand");
            text.Should().Contain("ChangeProfileCommand");
            text.Should().Contain("IsScanning");
            text.Should().Contain("HasResults");
            text.Should().Contain("ProgressPercentage");
            text.Should().Contain("ProgressLabel");
            text.Should().Contain("DashboardState");
            text.Should().Contain("NoDocument");
            text.Should().Contain("Ready");
            text.Should().Contain("Scanning");
            text.Should().Contain("Results");
            text.Should().Contain("Error");
            text.Should().Contain("RevitRequestResponse");
            text.Should().Contain("OperationProgress");
            text.Should().Contain("OperationCompleted");
            text.Should().Contain("ActionFailed");
        }

        [Fact]
        public void DashboardView_MatchesRequiredDashboardScreenStructure()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");

            text.Should().Contain("SelectedProfile");
            text.Should().Contain("SelectedScope");
            text.Should().Contain("RunScanCommand");
            text.Should().Contain("Overall Model Health");
            text.Should().Contain("Data Completeness");
            text.Should().Contain("Naming Compliance");
            text.Should().Contain("Documentation Readiness");
            text.Should().Contain("Delivery Readiness");
            text.Should().Contain("Errors");
            text.Should().Contain("Warnings");
            text.Should().Contain("Info");
            text.Should().Contain("Category Breakdown");
            text.Should().Contain("Recent Critical Issues");
            text.Should().Contain("Scan Comparison");
            text.Should().Contain("ProgressPanel");
            text.Should().Contain("ScoreCard");
            text.Should().Contain("SeverityBadge");
        }

        [Fact]
        public void ReusableControls_ProvideScoreBadgesAndProgressOverlay()
        {
            var scoreCard = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ScoreCard.xaml");
            scoreCard.Should().Contain("ScoreValue");
            scoreCard.Should().Contain("ScoreLabel");
            scoreCard.Should().Contain("Path");
            scoreCard.Should().Contain("ProgressBar");

            var severityBadge = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "SeverityBadge.xaml");
            severityBadge.Should().Contain("Severity");
            severityBadge.Should().Contain("Count");
            severityBadge.Should().Contain("Icon");

            var progressPanel = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ProgressPanel.xaml");
            progressPanel.Should().Contain("ProgressPercentage");
            progressPanel.Should().Contain("ProgressLabel");
            progressPanel.Should().Contain("CancelScanCommand");
        }

        [Fact]
        public void ProgressBars_UseOneWayBindingsForReadOnlyViewModelValues()
        {
            var scoreCard = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ScoreCard.xaml");
            var progressPanel = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ProgressPanel.xaml");
            var dashboard = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");

            scoreCard.Should().Contain("Value=\"{Binding ScoreValue, Mode=OneWay}\"");
            progressPanel.Should().Contain("Value=\"{Binding ProgressPercentage, Mode=OneWay}\"");
            dashboard.Should().Contain("Value=\"{Binding IssueCount, Mode=OneWay}\"");
        }

        [Fact]
        public void MainWindow_RoutesDashboardAndExternalEventResponses()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            mainWindow.Should().Contain("DashboardView");

            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            mainViewModel.Should().Contain("Dashboard");
            mainViewModel.Should().Contain("HandleRevitResponse");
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
