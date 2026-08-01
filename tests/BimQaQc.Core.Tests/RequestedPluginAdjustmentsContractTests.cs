using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class RequestedPluginAdjustmentsContractTests
    {
        [Fact]
        public void Sidebar_UsesReferenceNavigationWithRunScanAndSettings()
        {
            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");

            mainViewModel.Should().Contain("InspectorViewKind.RunScan, \"Run Scan\"");
            mainViewModel.Should().Contain("Settings = new SettingsViewModel");
            mainViewModel.Should().Contain("InspectorViewKind.Settings");
            mainViewModel.Should().Contain("? Settings");
            mainWindow.Should().Contain("SidebarIconText");
            mainWindow.Should().Contain("ActiveSidebarItemStyle");
            mainWindow.Should().Contain("ProjectHeaderTitle");
            mainWindow.Should().Contain("SettingsViewModel");
            mainWindow.Should().Contain("SettingsView");
        }

        [Fact]
        public void SidebarActiveBackgroundResource_IsDefinedInDesignSystem()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            var designSystem = Read("src", "BimQaQc.RevitAddin", "UI", "Styles", "DesignSystem.xaml");

            mainWindow.Should().Contain("SecondaryContainerBrush");
            designSystem.Should().Contain("x:Key=\"SecondaryContainerBrush\"");
        }

        [Fact]
        public void SidebarSettings_IsDockedAtBottomAndRunScanHasItsOwnView()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");

            mainWindow.Should().Contain("LastChildFill=\"False\"");
            mainWindow.Should().Contain("DockPanel.Dock=\"Bottom\"");
            mainWindow.Should().Contain("RunScanView");
            mainViewModel.Should().Contain("RunScan = new RunScanViewModel(Dashboard, ShowDashboard)");
            mainViewModel.Should().Contain("ActiveNavigationItem.Kind == InspectorViewKind.RunScan");
            mainViewModel.Should().Contain("ActiveNavigationItem.Kind == InspectorViewKind.Dashboard");
        }

        [Fact]
        public void RunScanView_UsesOriginalConfigurationAndExecutionLayout()
        {
            var runScanView = Read("src", "BimQaQc.RevitAddin", "UI", "RunScanView.xaml");
            var runScanViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "RunScanViewModel.cs");
            var dashboardViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");
            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");

            runScanView.Should().Contain("Scan Configuration");
            runScanView.Should().Contain("Execution State");
            runScanView.Should().Contain("Active QA Profile");
            runScanView.Should().Contain("Scope");
            runScanView.Should().Contain("Whole Model");
            runScanView.Should().Contain("Selected Elements");
            runScanView.Should().Contain("Disciplines");
            runScanView.Should().Contain("Target Categories");
            runScanView.Should().Contain("Elements Processed");
            runScanView.Should().Contain("Content=\"Pause\"");
            runScanView.Should().Contain("Content=\"Cancel\"");
            runScanView.Should().Contain("RunScanCommand");
            runScanView.Should().Contain("CancelScanCommand");
            runScanView.Should().Contain("Ready to Scan");
            runScanView.Should().Contain("ReadyScanProgressPanel");
            runScanView.Should().Contain("Scan progress");
            runScanView.Should().Contain("Value=\"{Binding DisplayedProgressPercentage, Mode=OneWay}\"");
            runScanView.Should().Contain("Text=\"{Binding DisplayedProgressPercentageText}\"");
            runScanView.Should().Contain("Scan Completed");
            runScanView.Should().Contain("View Results");
            runScanView.Should().Contain("BeginStoryboard");
            runScanView.Should().Contain("DoubleAnimation");
            runScanView.Should().Contain("ActiveStateVisibility");
            runScanView.Should().Contain("CompletedStateVisibility");
            runScanView.Should().Contain("ViewResultsCommand");
            runScanView.Should().Contain("SelectScopeCommand");
            runScanView.Should().Contain("CategorySelectionToggleText");
            runScanView.Should().Contain("Deselect All");

            runScanViewModel.Should().Contain("TargetCategories");
            runScanViewModel.Should().Contain("ScopeOptions");
            runScanViewModel.Should().Contain("ViewResultsCommand");
            runScanViewModel.Should().Contain("SelectScopeCommand");
            runScanViewModel.Should().Contain("ToggleAllCategoriesCommand");
            runScanViewModel.Should().Contain("CategorySelectionToggleText");
            runScanViewModel.Should().Contain("RebuildTargetCategoriesForProfile");
            runScanViewModel.Should().Contain("GetProfileTargetCategories");
            runScanViewModel.Should().Contain("CategoryFilter");
            runScanViewModel.Should().Contain("ActiveStateVisibility");
            runScanViewModel.Should().Contain("CompletedStateVisibility");
            runScanViewModel.Should().Contain("CompletedSummaryText");
            runScanViewModel.Should().Contain("DispatcherTimer");
            runScanViewModel.Should().Contain("DisplayedProgressPercentage");
            runScanViewModel.Should().Contain("DisplayedProgressPercentageText");
            runScanViewModel.Should().Contain("StartProgressAnimation");
            runScanViewModel.Should().Contain("StopProgressAnimation");
            runScanViewModel.Should().Contain("Math.Max(Dashboard.ProgressPercentage, _animatedProgressPercentage)");
            runScanViewModel.Should().Contain("Dashboard.HasResults");
            runScanViewModel.Should().Contain("RaiseExecutionStateProperties");
            dashboardViewModel.Should().Contain("SelectedCategories");
            dashboardViewModel.Should().Contain("ElementsProcessedText");
            dashboardViewModel.Should().Contain("SelectedScope == ScanScope.SelectedCategories");
            mainViewModel.Should().Contain("new RunScanViewModel(Dashboard, ShowDashboard)");
            mainViewModel.Should().Contain("private void ShowDashboard()");
            mainViewModel.Should().Contain("InspectorViewKind.Dashboard");
        }

        [Fact]
        public void RunScanBackend_SendsEarlyProgressBeforeElementCollection()
        {
            var request = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "RunScanRequest.cs");

            request.Should().Contain("Preparing scan scope.");
            request.Should().Contain("percentage = 1");
            request.IndexOf("Preparing scan scope.").Should().BeLessThan(request.IndexOf("collector.Collect"));
        }

        [Fact]
        public void ScanScopeBackend_OnlyAppliesCategoriesForTargetCategoryScope()
        {
            var collector = Read("src", "BimQaQc.RevitAddin", "RevitServices", "ElementSnapshotCollector.cs");
            var dashboardViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");

            collector.Should().Contain("safeOptions.Scope != ScanScope.SelectedCategories");
            collector.Should().Contain("return Array.Empty<ElementId>();");
            dashboardViewModel.Should().Contain("SelectedScope == ScanScope.SelectedCategories");
            dashboardViewModel.Should().Contain("SelectedCategories.ToList()");
        }

        [Fact]
        public void Dashboard_KeepsUnscannedStateHistoryAndRecentIssueSelection()
        {
            var dashboardView = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");
            var dashboardViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "DashboardViewModel.cs");
            var scoreCard = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ScoreCard.xaml");
            var host = Read("src", "BimQaQc.RevitAddin", "UI", "InspectorWindowHost.cs");
            var command = Read("src", "BimQaQc.RevitAddin", "Commands", "ShowQaPanelCommand.cs");

            dashboardViewModel.Should().Contain("CreateUnscannedScore");
            dashboardViewModel.Should().Contain("\"Not scanned\"");
            dashboardViewModel.Should().Contain("LoadLatest(LastProjectGuid, SelectedProfile.Id)");
            dashboardViewModel.Should().Contain("SetProjectContext");
            dashboardViewModel.Should().Contain("SelectCriticalIssueCommand");
            dashboardViewModel.Should().Contain("new SelectElementRequest");

            scoreCard.Should().Contain("ScoreText");
            dashboardView.Should().Contain("SelectCriticalIssueCommand");
            dashboardView.Should().Contain("IssueRowButtonStyle");
            dashboardView.Should().Contain("Command=\"{Binding DataContext.SelectCriticalIssueCommand");
            dashboardView.Should().Contain("Property=\"Cursor\" Value=\"Hand\"");
            dashboardView.Should().NotContain("Content=\"Select\"");
            host.Should().Contain("ShowOrActivate(IntPtr ownerHandle, string projectName, string modelFileName, string projectGuid)");
            command.Should().Contain("context.Value!.ProjectGuid");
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
        public void ScanHeader_DoesNotShowProductTitleBesideScanSetup()
        {
            var dashboardView = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml");

            dashboardView.Should().NotContain("ProjectTitle");
        }

        [Fact]
        public void MainWindow_ShowsRealProjectAndModelFileHeaderForAllViews()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            var command = Read("src", "BimQaQc.RevitAddin", "Commands", "ShowQaPanelCommand.cs");
            var host = Read("src", "BimQaQc.RevitAddin", "UI", "InspectorWindowHost.cs");
            var context = Read("src", "BimQaQc.RevitAddin", "RevitServices", "RevitDocumentContext.cs");

            mainWindow.Should().Contain("ProjectHeaderTitle");
            mainWindow.Should().Contain("ModelFileName");
            mainWindow.Should().Contain("Style=\"{StaticResource HeaderSectionText}\"");
            mainWindow.IndexOf("ProjectHeaderTitle").Should().BeLessThan(mainWindow.IndexOf("ActiveContent"));
            mainWindow.Should().NotContain("Content=\"QA Profile\"");
            mainWindow.Should().NotContain("Content=\"Run Scan\"");
            mainWindow.Should().NotContain("RunScanCommand");

            mainViewModel.Should().Contain("ProjectHeaderTitle");
            mainViewModel.Should().Contain("\" - BIM Model\"");
            mainViewModel.Should().NotContain("Project Name - BIM Model");
            mainViewModel.Should().Contain("UpdateDocumentContext");

            command.Should().Contain("RevitDocumentContext.Create(doc)");
            command.Should().Contain("context.Value!.ProjectGuid");
            host.Should().Contain("ShowOrActivate(IntPtr ownerHandle, string projectName, string modelFileName, string projectGuid)");
            host.Should().Contain("viewModel.UpdateDocumentContext(projectName, modelFileName, projectGuid)");
            context.Should().Contain("document.ProjectInformation");
            context.Should().Contain("FileName");
            context.Should().Contain("ProjectHistoryKey.Create");
            context.Should().Contain("RuntimeHelpers.GetHashCode(document)");
            context.Should().Contain("IsPlaceholderProjectName");
            context.Should().Contain("\"Project Name\"");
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
