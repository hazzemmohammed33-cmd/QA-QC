using System.IO;
using System.Linq;
using BimQaQc.Core.Profiles;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Profiles
{
    public sealed class ProfileLoaderTests
    {
        [Fact]
        public void Load_ReadsValidProfileJson()
        {
            var path = WriteTempProfile("valid-profile.json", ValidProfileJson);

            var result = ProfileLoader.Load(path);

            result.Success.Should().BeTrue(result.Message);
            result.Value!.Id.Should().Be("general-model-qa");
            result.Value.Rules.Should().ContainSingle();
            result.Value.Rules[0].Operator.Should().Be(RuleOperator.NotEmpty);
        }

        [Fact]
        public void Load_FailsForMalformedJson()
        {
            var path = WriteTempProfile("malformed-profile.json", "{ this is not json");

            var result = ProfileLoader.Load(path);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Failed to load profile");
        }

        [Fact]
        public void Load_FailsForInvalidProfile()
        {
            var path = WriteTempProfile("invalid-profile.json", "{\"id\":\"empty\",\"name\":\"Empty\",\"rules\":[]}");

            var result = ProfileLoader.Load(path);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("at least one rule");
        }

        [Fact]
        public void SampleProfiles_ArePresentAndValid()
        {
            var profileDirectory = Path.Combine(RepositoryRoot, "profiles");
            var expectedFiles = new[]
            {
                "general-model-qa.json",
                "pre-delivery-qa.json",
                "coordination-qa.json",
                "ifc-export-qa.json"
            };

            foreach (var file in expectedFiles)
            {
                var path = Path.Combine(profileDirectory, file);
                File.Exists(path).Should().BeTrue(file);
                ProfileLoader.Load(path).Success.Should().BeTrue(file);
            }
        }

        [Fact]
        public void LoadDirectory_ReturnsValidProfilesSortedByName()
        {
            var profileDirectory = Path.Combine(RepositoryRoot, "profiles");

            var result = ProfileLoader.LoadDirectory(profileDirectory);

            result.Success.Should().BeTrue(result.Message);
            result.Value.Should().NotBeNull();
            result.Value!.Should().HaveCount(4);
            result.Value.Select(profile => profile.Name)
                .Should()
                .BeInAscendingOrder();
        }

        private static string WriteTempProfile(string fileName, string content)
        {
            var directory = Path.Combine(Path.GetTempPath(), "BimQaQcTests");
            Directory.CreateDirectory(directory);
            var path = Path.Combine(directory, fileName);
            File.WriteAllText(path, content);
            return path;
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

        private const string ValidProfileJson = @"{
  ""id"": ""general-model-qa"",
  ""name"": ""General Model QA"",
  ""description"": ""Baseline model data checks."",
  ""scoreWeights"": {
    ""errorWeight"": 10,
    ""warningWeight"": 3,
    ""infoWeight"": 1
  },
  ""rules"": [
    {
      ""id"": ""rule-mark-required"",
      ""name"": ""Mark required"",
      ""categoryFilter"": ""Doors"",
      ""parameterName"": ""Mark"",
      ""operator"": ""NotEmpty"",
      ""severity"": ""Error"",
      ""message"": ""Door Mark is required."",
      ""fixSuggestion"": ""Fill Mark with the project door identifier."",
      ""assignedDiscipline"": ""Architecture""
    }
  ]
}";
    }
}
