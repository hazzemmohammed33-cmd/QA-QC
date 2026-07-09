using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests
{
    public sealed class Phase1ShellContractTests
    {
        [Fact]
        public void RevitAddinProject_EnablesWpfAndKeepsRevitReferencesOutOfOutput()
        {
            var project = XDocument.Load(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "BimQaQc.RevitAddin.csproj"));
            var properties = project.Descendants("PropertyGroup").Elements().ToDictionary(element => element.Name.LocalName, element => element.Value);

            properties["TargetFramework"].Should().Be("net48");
            properties["UseWPF"].Should().Be("true");

            var references = project.Descendants("Reference")
                .Where(reference =>
                {
                    var include = reference.Attribute("Include")?.Value;
                    return include == "RevitAPI" || include == "RevitAPIUI";
                })
                .ToList();

            references.Should().HaveCount(2);
            references.Select(reference => reference.Element("Private")?.Value)
                .Should()
                .OnlyContain(value => value == "false");
        }

        [Fact]
        public void Phase1ShellFiles_ArePresent()
        {
            var expectedFiles = new[]
            {
                Path.Combine("src", "BimQaQc.RevitAddin", "App.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "Commands", "ShowQaPanelCommand.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "Ribbon", "RibbonBuilder.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "Ribbon", "Availability", "ProjectDocumentAvailability.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "InspectorWindowHost.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "MainWindow.xaml.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "ViewModels", "MainViewModel.cs"),
                Path.Combine("src", "BimQaQc.RevitAddin", "UI", "Styles", "DesignSystem.xaml"),
                Path.Combine("src", "BimQaQc.RevitAddin", "Resources", "BimQaQc.addin")
            };

            var missingFiles = expectedFiles
                .Where(relativePath => !File.Exists(Path.Combine(RepositoryRoot, relativePath)))
                .ToList();

            missingFiles.Should().BeEmpty();
        }

        [Fact]
        public void AddinManifest_RegistersApplicationAndCommand()
        {
            var manifest = XDocument.Load(Path.Combine(RepositoryRoot, "src", "BimQaQc.RevitAddin", "Resources", "BimQaQc.addin"));

            var addins = manifest.Descendants("AddIn").ToList();
            addins.Select(addin => addin.Attribute("Type")?.Value)
                .Should()
                .Contain(new[] { "Application", "Command" });

            addins.Select(addin => addin.Element("FullClassName")?.Value)
                .Should()
                .Contain(new[] { "BimQaQc.RevitAddin.App", "BimQaQc.RevitAddin.Commands.ShowQaPanelCommand" });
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
