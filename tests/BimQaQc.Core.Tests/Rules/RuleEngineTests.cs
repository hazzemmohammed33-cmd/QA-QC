using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using BimQaQc.Core.Scanning;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class RuleEngineTests
    {
        [Fact]
        public void Evaluate_ReturnsScanResultWithIssuesFromMultipleRules()
        {
            var profile = new QaProfile
            {
                Id = "general-model-qa",
                Name = "General Model QA",
                Rules = new List<RuleDefinition>
                {
                    new RuleDefinition
                    {
                        Id = "door-mark-required",
                        Name = "Door Mark required",
                        CategoryFilter = "Doors",
                        ParameterName = "Mark",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Error,
                        Message = "Door Mark is required.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    },
                    new RuleDefinition
                    {
                        Id = "door-fire-rating",
                        Name = "Door Fire Rating",
                        CategoryFilter = "Doors",
                        ParameterName = "Fire Rating",
                        Operator = RuleOperator.InAllowedValues,
                        AllowedValues = new List<string> { "FR30", "FR60" },
                        Severity = IssueSeverity.Warning,
                        Message = "Door Fire Rating must be approved.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    },
                    new RuleDefinition
                    {
                        Id = "wall-mark-required",
                        Name = "Wall Mark required",
                        CategoryFilter = "Walls",
                        ParameterName = "Mark",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Info,
                        Message = "Wall Mark is required.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    }
                }
            };

            var door = RuleTestData.Snapshot("Doors");
            door.Parameters["Fire Rating"] = "UNKNOWN";
            var wall = RuleTestData.Snapshot("Walls");
            wall.UniqueId = "wall-1";
            wall.Parameters["Mark"] = "W-001";

            var result = new RuleEngine().Evaluate(profile, new[] { door, wall });

            result.ProfileId.Should().Be("general-model-qa");
            result.ProfileName.Should().Be("General Model QA");
            result.ElementCount.Should().Be(2);
            result.Issues.Should().HaveCount(2);
            result.Issues.Select(issue => issue.RuleId)
                .Should()
                .BeEquivalentTo("door-mark-required", "door-fire-rating");
            result.Issues.Select(issue => issue.Fingerprint).Distinct().Should().HaveCount(2);
        }

        [Fact]
        public void Evaluate_ProducesStableFingerprintsAcrossRuns()
        {
            var profile = new QaProfile
            {
                Id = "profile",
                Name = "Profile",
                Rules = new List<RuleDefinition>
                {
                    RuleTestData.Rule(RuleOperator.NotEmpty)
                }
            };
            var snapshot = RuleTestData.Snapshot();

            var first = new RuleEngine().Evaluate(profile, new[] { snapshot });
            var second = new RuleEngine().Evaluate(profile, new[] { snapshot });

            second.Issues[0].Fingerprint.Should().Be(first.Issues[0].Fingerprint);
        }

        [Fact]
        public void Evaluate_SkipsDisabledRules()
        {
            var profile = new QaProfile
            {
                Id = "profile",
                Name = "Profile",
                Rules = new List<RuleDefinition>
                {
                    new RuleDefinition
                    {
                        Id = "noisy-workset-rule",
                        Name = "Workset required",
                        CategoryFilter = "Model Elements",
                        ParameterName = "Workset",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Info,
                        Message = "Workset is required.",
                        AssignedDiscipline = IssueDiscipline.BimCoordination,
                        IsEnabled = false
                    }
                }
            };

            var snapshot = RuleTestData.Snapshot("Doors");

            var result = new RuleEngine().Evaluate(profile, new[] { snapshot });

            result.Issues.Should().BeEmpty();
        }
    }
}
