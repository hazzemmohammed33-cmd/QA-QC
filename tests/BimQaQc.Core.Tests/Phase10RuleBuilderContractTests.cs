using System.IO;
using System.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase10RuleBuilderContractTests
    {
        [Fact]
        public void Phase10RuleBuilderContract_IsPresent()
        {
            var path = Path.Combine(RepositoryRoot, "docs", "phase-10-rule-builder-contract.md");

            File.Exists(path).Should().BeTrue();
            var text = File.ReadAllText(path);

            text.Should().Contain("Feature: Rule Builder UI");
            text.Should().Contain("UI surface: Modeless WPF rule builder view");
            text.Should().Contain("Data direction: validate/write");
            text.Should().Contain("Naming contract: configurable validation rule patterns");
            text.Should().Contain("ExternalEvent needs: TestRule dry run through RevitRequestDispatcher");
        }

        [Fact]
        public void RuleBuilderFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "RuleBuilderView.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "RuleBuilderView.xaml.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "RuleBuilderViewModel.cs"),
                Path.Combine("src", "BimQaQc.Infrastructure", "Files", "ProfileFileStore.cs")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void RuleBuilderViewModel_ExposesProfilesRulesCommandsAndValidation()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "RuleBuilderViewModel.cs");

            text.Should().Contain("INotifyDataErrorInfo");
            text.Should().Contain("QaProfile");
            text.Should().Contain("RuleDefinition");
            text.Should().Contain("SelectedProfile");
            text.Should().Contain("SelectedRule");
            text.Should().Contain("Profiles");
            text.Should().Contain("Rules");
            text.Should().Contain("CategoryOptions");
            text.Should().Contain("OperatorOptions");
            text.Should().Contain("SeverityOptions");
            text.Should().Contain("DisciplineOptions");
            text.Should().Contain("SaveRuleCommand");
            text.Should().Contain("TestRuleCommand");
            text.Should().Contain("DeleteRuleCommand");
            text.Should().Contain("NewRuleCommand");
            text.Should().Contain("ValidateCurrentRule");
            text.Should().Contain("ProfileValidator");
            text.Should().Contain("ErrorsChanged");
        }

        [Fact]
        public void RuleBuilderView_MatchesRequiredRuleBuilderScreenStructure()
        {
            var text = Read("src", "BimQaQc.RevitAddin", "UI", "RuleBuilderView.xaml");

            text.Should().Contain("SelectedProfile");
            text.Should().Contain("Existing Rules");
            text.Should().Contain("Rules");
            text.Should().Contain("Category");
            text.Should().Contain("Parameter");
            text.Should().Contain("Condition");
            text.Should().Contain("Expected Value");
            text.Should().Contain("Allowed Values");
            text.Should().Contain("Error");
            text.Should().Contain("Warning");
            text.Should().Contain("Info");
            text.Should().Contain("Message");
            text.Should().Contain("Fix Suggestion");
            text.Should().Contain("Assigned Discipline");
            text.Should().Contain("Save Rule");
            text.Should().Contain("Test Rule");
            text.Should().Contain("Delete Rule");
            text.Should().Contain("Validation");
        }

        [Fact]
        public void MainWindow_RoutesRuleBuilderView()
        {
            var mainWindow = Read("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml");
            mainWindow.Should().Contain("RuleBuilderView");

            var mainViewModel = Read("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs");
            mainViewModel.Should().Contain("RuleBuilder");
            mainViewModel.Should().Contain("InspectorViewKind.RuleBuilder");
            mainViewModel.Should().Contain("RuleBuilderViewModel");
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
