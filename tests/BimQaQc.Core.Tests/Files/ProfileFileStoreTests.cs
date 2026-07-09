using System;
using System.Collections.Generic;
using System.IO;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Infrastructure.Files;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Files
{
    public sealed class ProfileFileStoreTests : IDisposable
    {
        private readonly string _directory;

        public ProfileFileStoreTests()
        {
            _directory = Path.Combine(Path.GetTempPath(), "BimQaQcProfileFileStoreTests", Guid.NewGuid().ToString("N"));
        }

        [Fact]
        public void Save_WritesProfileJsonThatProfileLoaderCanRead()
        {
            var store = new ProfileFileStore(_directory);
            var profile = new QaProfile
            {
                Id = "custom-rules",
                Name = "Custom Rules",
                Description = "User-created validation rules.",
                Rules = new List<RuleDefinition>
                {
                    new RuleDefinition
                    {
                        Id = "door-mark-required",
                        Name = "Door Mark Required",
                        CategoryFilter = "Doors",
                        ParameterName = "Mark",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Error,
                        Message = "Door Mark is required.",
                        FixSuggestion = "Fill Mark before delivery.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    }
                }
            };

            var path = store.Save(profile);

            File.Exists(path).Should().BeTrue();
            Path.GetFileName(path).Should().Be("custom-rules.json");

            var loaded = ProfileLoader.Load(path);
            loaded.Success.Should().BeTrue(loaded.Message);
            loaded.Value!.Rules.Should().ContainSingle();
            loaded.Value.Rules[0].Operator.Should().Be(RuleOperator.NotEmpty);
            loaded.Value.Rules[0].Severity.Should().Be(IssueSeverity.Error);
        }

        public void Dispose()
        {
            if (Directory.Exists(_directory))
            {
                Directory.Delete(_directory, recursive: true);
            }
        }
    }
}
