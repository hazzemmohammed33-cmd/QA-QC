using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class IssueUsabilityAdjustmentsContractTests
    {
        [Fact]
        public void BundledWorksetRules_AreDisabledByDefault()
        {
            var coordination = Read("profiles", "coordination-qa.json");
            var general = Read("profiles", "general-model-qa.json");

            coordination.Should().Contain("\"id\": \"coord-workset-model-elements\"");
            coordination.Should().Contain("\"isEnabled\": false");
            general.Should().Contain("\"id\": \"gen-workset-required\"");
            general.Should().Contain("\"isEnabled\": false");
        }

        [Fact]
        public void IssuesUi_DefaultsToAllAndShowsPriorityAccordions()
        {
            var viewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs");
            var view = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml");

            viewModel.Should().Contain("_selectedSeverity = AllFilter");
            viewModel.Should().Contain("IssueGroups");
            viewModel.Should().Contain("IssueGroupingService.Group");
            viewModel.Should().Contain("IssueSeveritySections");

            view.Should().Contain("IssueSeveritySections");
            view.Should().Contain("Count");
            view.Should().Contain("Search issues...");
            view.Should().Contain("Only fixable");
            view.Should().Contain("Collapse All");
        }

        [Fact]
        public void IssuesUi_UsesPrioritySeveritySectionsWithSelectableGroups()
        {
            var viewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs");
            var view = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml");
            var detailPanel = Read("src", "BimQaQc.RevitAddin", "UI", "IssueDetailPanel.xaml");

            viewModel.Should().Contain("IssueSeveritySections");
            viewModel.Should().Contain("ToggleSeveritySectionCommand");
            viewModel.Should().Contain("SelectIssueGroupCommand");
            viewModel.Should().Contain("ToggleIssueGroupCommand");
            viewModel.Should().Contain("SelectedIssueGroup");
            viewModel.Should().Contain("IssueSeveritySectionViewModel");
            viewModel.Should().Contain("IssueGroupViewModel");
            viewModel.Should().Contain("IsolateElementCommand");
            viewModel.Should().Contain("IsolateElementRequest");

            view.Should().Contain("IssueSeveritySections");
            view.Should().Contain("ToggleSeveritySectionCommand");
            view.Should().Contain("ToggleIssueGroupCommand");
            view.Should().Contain("ElementCountText");
            view.Should().Contain("RuleId");
            view.Should().Contain("Elements");
            view.Should().Contain("Element ID");
            view.Should().Contain("Unique ID");
            view.Should().Contain("Action");
            view.Should().Contain("Only fixable");
            view.Should().Contain("Collapse All");
            view.Should().NotContain("<WrapPanel />");
            view.Should().NotContain("<DataGrid");

            detailPanel.Should().Contain("Element Details");
            detailPanel.Should().Contain("Problem");
            detailPanel.Should().Contain("Fix Guidance");
            detailPanel.Should().Contain("IsolateElementCommand");
            detailPanel.Should().Contain("ApplyAutoFixCommand");
            detailPanel.Should().Contain("ChangeStatusCommand");
            detailPanel.Should().Contain("Mark Resolved");
        }

        [Fact]
        public void SelectAndZoom_UseClearUserMessagesForHiddenOrUnviewableElements()
        {
            var navigator = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ElementNavigator.cs");
            var select = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "SelectElementRequest.cs");
            var zoom = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ZoomToElementRequest.cs");
            var issuesView = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml");

            navigator.Should().Contain("cannot be shown in the current view");
            navigator.Should().Contain("try opening a 3D view");
            select.Should().Contain("Element selected. Use Zoom to bring it into view");
            zoom.Should().Contain("Element zoomed in the active view");
            issuesView.Should().Contain("SelectElementCommand");
            issuesView.Should().Contain("ZoomToElementCommand");
            issuesView.Should().Contain("ToolTip=\"Select in Revit\"");
            issuesView.Should().Contain("ToolTip=\"Zoom to element\"");
        }

        [Fact]
        public void IsolateElement_IsWiredThroughExternalEventBackend()
        {
            var requestPath = Path.Combine(
                RepositoryRoot,
                "src",
                "BimQaQc.RevitAddin",
                "ExternalEvents",
                "Requests",
                "IsolateElementRequest.cs");
            File.Exists(requestPath).Should().BeTrue();

            var request = File.ReadAllText(requestPath);
            var viewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "IssuesViewModel.cs");
            var navigator = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ElementNavigator.cs");

            request.Should().Contain("Name => \"IsolateElement\"");
            request.Should().Contain("ElementNavigator");
            navigator.Should().Contain("IsolateElement");
            navigator.Should().Contain("IsolateElementsTemporary");
            viewModel.Should().Contain("new IsolateElementRequest");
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
