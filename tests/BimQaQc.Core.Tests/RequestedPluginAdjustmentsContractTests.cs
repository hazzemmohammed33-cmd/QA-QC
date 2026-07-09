using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class RequestedPluginAdjustmentsContractTests
    {
        [Fact]
        public void Sidebar_RemovesRunScanAndRoutesSettingsTab()
        {
            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");

            mainViewModel.Should().NotContain("InspectorViewKind.RunScan, \"Run Scan\"");
            mainViewModel.Should().Contain("Settings = new SettingsViewModel");
            mainViewModel.Should().Contain("InspectorViewKind.Settings");
            mainViewModel.Should().Contain("? Settings");
            mainWindow.Should().Contain("SettingsViewModel");
            mainWindow.Should().Contain("SettingsView");
        }

        [Fact]
        public void SettingsTab_HasViewViewModelAndPersistentControls()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "SettingsView.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "SettingsView.xaml.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "SettingsViewModel.cs"),
                Path.Combine("src", "BimQaQc.Infrastructure", "Settings", "AppSettings.cs"),
                Path.Combine("src", "BimQaQc.Infrastructure", "Settings", "SettingsRepository.cs")
            };

            expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .Should()
                .BeEmpty();

            var settingsView = Read("src", "BimQaQc.RevitAddin", "UI", "SettingsView.xaml");
            settingsView.Should().Contain("ProfileDirectory");
            settingsView.Should().Contain("HistoryDirectory");
            settingsView.Should().Contain("ReportDirectory");
            settingsView.Should().Contain("OpenHtmlReportsAfterExport");
            settingsView.Should().Contain("AutoSaveIssueState");
            settingsView.Should().Contain("SaveSettingsCommand");
            settingsView.Should().Contain("ResetDefaultsCommand");
        }

        [Fact]
        public void IssueStatusAndNotes_AreWiredToPersistence()
        {
            var issuesViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs");
            var dashboardViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");
            var qaIssue = Read("src", "BimQaQc.Core", "Issues", "QaIssue.cs");

            qaIssue.Should().Contain("public string Note");
            dashboardViewModel.Should().Contain("LastProjectGuid");
            issuesViewModel.Should().Contain("IssueStatePersistenceService");
            issuesViewModel.Should().Contain("SetProjectContext");
            issuesViewModel.Should().Contain("ApplySavedState");
            issuesViewModel.Should().Contain("SaveIssueState");
        }

        [Fact]
        public void RibbonIconAssets_AreRealAutomatedQaIcons()
        {
            var icon16 = new FileInfo(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "Resources", "Icons", "BimQaQc16.png"));
            var icon32 = new FileInfo(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "Resources", "Icons", "BimQaQc32.png"));

            icon16.Exists.Should().BeTrue();
            icon32.Exists.Should().BeTrue();
            icon16.Length.Should().BeGreaterThan(300);
            icon32.Length.Should().BeGreaterThan(700);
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
