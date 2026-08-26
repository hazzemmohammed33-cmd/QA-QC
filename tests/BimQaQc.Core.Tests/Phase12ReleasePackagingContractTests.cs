using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase12ReleasePackagingContractTests
    {
        [Fact]
        public void Phase12ReleaseEvidence_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-12-release-evidence.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Supported Revit versions: Revit 2024");
            text.Should().Contain("Build configuration: Release");
            text.Should().Contain("Unit test command and result:");
            text.Should().Contain("Manual smoke test models:");
            text.Should().Contain("Install path tested:");
            text.Should().Contain("Manifest path tested:");
            text.Should().Contain("Startup result:");
            text.Should().Contain("Primary workflow result:");
            text.Should().Contain("Failure/edge-case tests:");
            text.Should().Contain("Known limitations:");
            text.Should().Contain("Rollback steps:");
            text.Should().Contain("The packaged add-in was installed and launched successfully by the author");
            text.Should().Contain("The author exercised the QA/QC workflow against a Revit model");
            text.Should().NotContain("No manual Revit smoke test executed in this environment");
        }

        [Fact]
        public void ReleaseHardeningDocs_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("docs", "phase-12-release-evidence.md"),
                Path.Combine("docs", "revit-2024-smoke-test-matrix.md"),
                Path.Combine("docs", "release-checklist-revit-2024.md"),
                Path.Combine("docs", "release-notes-internal-pilot.md")
            };

            var missing = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missing.Should().BeEmpty();
        }

        [Fact]
        public void SmokeTestMatrix_CoversImplementationPlanWorkflow()
        {
            var text = Read("docs", "revit-2024-smoke-test-matrix.md");

            text.Should().Contain("Revit 2024 starts with add-in");
            text.Should().Contain("Ribbon tab appears");
            text.Should().Contain("No active document");
            text.Should().Contain("Open Inspector");
            text.Should().Contain("Run scan with General QA profile");
            text.Should().Contain("Select element");
            text.Should().Contain("Zoom to element");
            text.Should().Contain("Export CSV report");
            text.Should().Contain("Export HTML report");
            text.Should().Contain("Apply auto-fix");
            text.Should().Contain("Close and reopen Inspector");
            text.Should().Contain("small model");
            text.Should().Contain("medium model");
            text.Should().Contain("large model");
        }

        [Fact]
        public void PackagingScripts_CopyBinariesProfilesAndGenerateManifest()
        {
            var packageScript = Read("scripts", "package-release.ps1");
            var manifestScript = Read("scripts", "generate-addin-manifest.ps1");
            var installerScript = Read("installer", "BimQaQcInstaller.ps1");

            packageScript.Should().Contain("dotnet build");
            packageScript.Should().Contain("-Configuration Release");
            packageScript.Should().Contain("BimQaQc.RevitAddin.dll");
            packageScript.Should().Contain("profiles");
            packageScript.Should().Contain("Resources\\Icons");
            packageScript.Should().Contain("RevitAPI*.dll");
            packageScript.Should().Contain("generate-addin-manifest.ps1");
            packageScript.Should().Contain("BimQaQc.addin");

            manifestScript.Should().Contain("BimQaQc.RevitAddin.App");
            manifestScript.Should().Contain("BimQaQc.RevitAddin.Commands.ShowQaPanelCommand");
            manifestScript.Should().Contain("Open Inspector");
            manifestScript.Should().Contain("BQQC");

            installerScript.Should().Contain("%AppData%\\Autodesk\\Revit\\Addins\\2024");
            installerScript.Should().Contain("%AppData%\\BimQaQc\\Profiles");
            installerScript.Should().Contain("Resources\\Icons");
            installerScript.Should().Contain("BimQaQc.addin");
            installerScript.Should().Contain("BimQaQc.RevitAddin.dll");
        }

        [Fact]
        public void ReleaseChecklist_IncludesSafetyUiAndPackagingSweeps()
        {
            var text = Read("docs", "release-checklist-revit-2024.md");

            text.Should().Contain("RevitAPI.dll is not copied");
            text.Should().Contain("ExternalEvent");
            text.Should().Contain("TransactionGroup");
            text.Should().Contain("read-only");
            text.Should().Contain("stale element");
            text.Should().Contain("empty state");
            text.Should().Contain("error state");
            text.Should().Contain("rollback");
        }

        [Fact]
        public void InspectorButton_DoesNotBlockReadOnlyProjectsBecauseWritesAreGuardedSeparately()
        {
            var availability = Read("src", "BimQaQc.RevitAddin", "Ribbon", "Availability", "ProjectDocumentAvailability.cs");
            var command = Read("src", "BimQaQc.RevitAddin", "Commands", "ShowQaPanelCommand.cs");
            var applyFix = Read("src", "BimQaQc.RevitAddin", "ExternalEvents", "Requests", "ApplyFixRequest.cs");

            availability.Should().NotContain("!doc.IsReadOnly");
            command.Should().NotContain("requires an editable project document");
            applyFix.Should().Contain("doc.IsReadOnly");
        }

        [Fact]
        public void WpfWindows_PreloadDesignResourcesBeforeXamlInitialization()
        {
            var loaderPath = Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "UI", "DesignResourceLoader.cs");
            var app = Read("src", "BimQaQc.RevitAddin", "App.cs");
            var host = Read("src", "BimQaQc.RevitAddin", "UI", "InspectorWindowHost.cs");
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml.cs");
            var fixPreviewDialog = Read("src", "BimQaQc.RevitAddin", "UI", "FixPreviewDialog.xaml.cs");
            var dashboardView = Read("src", "BimQaQc.RevitAddin", "UI", "DashboardView.xaml.cs");
            var issuesView = Read("src", "BimQaQc.RevitAddin", "UI", "IssuesView.xaml.cs");
            var ruleBuilderView = Read("src", "BimQaQc.RevitAddin", "UI", "RuleBuilderView.xaml.cs");
            var issueDetailPanel = Read("src", "BimQaQc.RevitAddin", "UI", "IssueDetailPanel.xaml.cs");
            var scoreCard = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ScoreCard.xaml.cs");
            var severityBadge = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "SeverityBadge.xaml.cs");
            var progressPanel = Read("src", "BimQaQc.RevitAddin", "UI", "Controls", "ProgressPanel.xaml.cs");

            File.Exists(loaderPath).Should().BeTrue();

            var loader = File.ReadAllText(loaderPath);
            loader.Should().Contain("Styles/DesignSystem.xaml");
            loader.Should().Contain("Application.Current");
            loader.Should().Contain("ShutdownMode.OnExplicitShutdown");
            app.Should().Contain("DesignResourceLoader.EnsureApplicationResources();");
            host.Should().Contain("DesignResourceLoader.EnsureApplicationResources();");
            AssertDesignResourcesPreloadBeforeInitialize(mainWindow);
            AssertDesignResourcesPreloadBeforeInitialize(fixPreviewDialog);
            AssertDesignResourcesPreloadBeforeInitialize(dashboardView);
            AssertDesignResourcesPreloadBeforeInitialize(issuesView);
            AssertDesignResourcesPreloadBeforeInitialize(ruleBuilderView);
            AssertDesignResourcesPreloadBeforeInitialize(issueDetailPanel);
            AssertDesignResourcesPreloadBeforeInitialize(scoreCard);
            AssertDesignResourcesPreloadBeforeInitialize(severityBadge);
            AssertDesignResourcesPreloadBeforeInitialize(progressPanel);
        }

        [Fact]
        public void OpenInspectorCommand_LogsWindowConstructionFailures()
        {
            var command = Read("src", "BimQaQc.RevitAddin", "Commands", "ShowQaPanelCommand.cs");
            var loggerPath = Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "Diagnostics", "AddinLogger.cs");

            File.Exists(loggerPath).Should().BeTrue();
            command.Should().Contain("try");
            command.Should().Contain("AddinLogger.LogException");
            command.Should().Contain("return Result.Failed");

            var logger = File.ReadAllText(loggerPath);
            logger.Should().Contain("BimQaQc");
            logger.Should().Contain("addin.log");
            logger.Should().Contain("exception.ToString()");
        }

        private static void AssertDesignResourcesPreloadBeforeInitialize(string source)
        {
            var preloadIndex = source.IndexOf("DesignResourceLoader.EnsureMerged(Resources);");
            var initializeIndex = source.IndexOf("InitializeComponent();");

            preloadIndex.Should().BeGreaterThanOrEqualTo(0);
            initializeIndex.Should().BeGreaterThan(preloadIndex);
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
