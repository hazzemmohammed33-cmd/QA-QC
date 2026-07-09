using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase7IssueNavigatorContractTests
    {
        [Fact]
        public void Phase7IssueNavigatorContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-7-issue-navigator-safety.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Issue Table & Navigator");
            text.Should().Contain("UI surface: Modeless WPF issues view");
            text.Should().Contain("States: Empty, Loaded, FilteredEmpty, StaleElement");
            text.Should().Contain("This element no longer exists in the model.");
            text.Should().Contain("Resolve ElementId at the last possible moment");
        }

        [Fact]
        public void IssueNavigatorUiFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "IssueDetailPanel.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void IssuesViewModel_ExposesRequiredBindingsCommandsAndStates()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs");

            text.Should().Contain("ObservableCollection<QaIssueViewModel>");
            text.Should().Contain("FilteredIssues");
            text.Should().Contain("SelectedSeverity");
            text.Should().Contain("SelectedStatus");
            text.Should().Contain("SelectedCategory");
            text.Should().Contain("SelectedDiscipline");
            text.Should().Contain("SearchText");
            text.Should().Contain("SelectElementCommand");
            text.Should().Contain("ZoomToElementCommand");
            text.Should().Contain("CopyElementIdCommand");
            text.Should().Contain("ChangeStatusCommand");
            text.Should().Contain("AddNoteCommand");
            text.Should().Contain("SelectedIssue");
            text.Should().Contain("IssuesState");
            text.Should().Contain("Empty");
            text.Should().Contain("Loaded");
            text.Should().Contain("FilteredEmpty");
            text.Should().Contain("StaleElement");
            text.Should().Contain("SelectElementRequest");
            text.Should().Contain("ZoomToElementRequest");
            text.Should().Contain("RevitRequestDispatcher");
            text.Should().Contain("RevitRequestResponse");
        }

        [Fact]
        public void IssuesView_MatchesRequiredIssueScreenStructure()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml");

            text.Should().Contain("SelectedSeverity");
            text.Should().Contain("SelectedStatus");
            text.Should().Contain("SelectedCategory");
            text.Should().Contain("SelectedDiscipline");
            text.Should().Contain("SearchText");
            text.Should().Contain("Clear Filters");
            text.Should().Contain("Severity");
            text.Should().Contain("Title");
            text.Should().Contain("Category");
            text.Should().Contain("Element ID");
            text.Should().Contain("Parameter");
            text.Should().Contain("Status");
            text.Should().Contain("Discipline");
            text.Should().Contain("Actions");
            text.Should().Contain("SelectElementCommand");
            text.Should().Contain("ZoomToElementCommand");
            text.Should().Contain("CopyElementIdCommand");
            text.Should().Contain("#F9FAFB");
            text.Should().Contain("#E6F4FA");
            text.Should().Contain("IssueDetailPanel");
            text.Should().Contain("Select All");
            text.Should().Contain("Apply Auto-Fix");
            text.Should().Contain("Export Selection");
        }

        [Fact]
        public void IssueDetailPanel_ShowsRequiredIssueFields()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "IssueDetailPanel.xaml");

            text.Should().Contain("Title");
            text.Should().Contain("Message");
            text.Should().Contain("FixSuggestion");
            text.Should().Contain("ElementId");
            text.Should().Contain("UniqueId");
            text.Should().Contain("Category");
            text.Should().Contain("Family");
            text.Should().Contain("Type");
            text.Should().Contain("Level");
            text.Should().Contain("Workset");
            text.Should().Contain("RuleId");
            text.Should().Contain("ChangeStatusCommand");
            text.Should().Contain("NoteText");
            text.Should().Contain("AddNoteCommand");
        }

        [Fact]
        public void MainWindow_RoutesIssuesViewAndScanResults()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            mainWindow.Should().Contain("IssuesView");
            mainWindow.Should().Contain("ActiveContent");

            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            mainViewModel.Should().Contain("Issues");
            mainViewModel.Should().Contain("ActiveContent");
            mainViewModel.Should().Contain("SetIssues");
            mainViewModel.Should().Contain("HandleRevitResponse");
        }

        [Fact]
        public void NavigationRequests_HandleStaleElementsAtExecutionTime()
        {
            var navigator = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ElementNavigator.cs");
            navigator.Should().Contain("doc.GetElement(elementId)");
            navigator.Should().Contain("This element no longer exists in the model.");

            var select = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "SelectElementRequest.cs");
            select.Should().Contain("ElementNavigator");
            select.Should().Contain("RevitRequestResponse.Failed");

            var zoom = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ZoomToElementRequest.cs");
            zoom.Should().Contain("ElementNavigator");
            zoom.Should().Contain("RevitRequestResponse.Failed");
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
