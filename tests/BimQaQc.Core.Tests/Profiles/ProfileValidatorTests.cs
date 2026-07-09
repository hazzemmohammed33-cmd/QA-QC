using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Profiles
{
    public sealed class ProfileValidatorTests
    {
        [Fact]
        public void Validate_AcceptsValidProfile()
        {
            var profile = CreateValidProfile();

            var result = ProfileValidator.Validate(profile);

            result.IsValid.Should().BeTrue();
            result.Errors.Should().BeEmpty();
        }

        [Fact]
        public void Validate_RejectsMissingRequiredFields()
        {
            var profile = CreateValidProfile();
            profile.Id = string.Empty;
            profile.Rules[0].Message = string.Empty;

            var result = ProfileValidator.Validate(profile);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(error => error.Contains("Profile Id"));
            result.Errors.Should().Contain(error => error.Contains("Message"));
        }

        [Fact]
        public void Validate_RejectsOperatorWithoutRequiredConfiguration()
        {
            var profile = CreateValidProfile();
            profile.Rules[0].Operator = RuleOperator.InAllowedValues;
            profile.Rules[0].AllowedValues.Clear();

            var result = ProfileValidator.Validate(profile);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(error => error.Contains("AllowedValues"));
        }

        [Fact]
        public void Validate_RejectsDuplicateRuleIds()
        {
            var profile = CreateValidProfile();
            profile.Rules.Add(new RuleDefinition
            {
                Id = "rule-mark-required",
                Name = "Duplicate",
                CategoryFilter = "Doors",
                ParameterName = "Fire Rating",
                Operator = RuleOperator.NotEmpty,
                Severity = IssueSeverity.Warning,
                Message = "Fire rating is missing.",
                AssignedDiscipline = IssueDiscipline.Architecture
            });

            var result = ProfileValidator.Validate(profile);

            result.IsValid.Should().BeFalse();
            result.Errors.Should().Contain(error => error.Contains("Duplicate rule id"));
        }

        private static QaProfile CreateValidProfile()
        {
            return new QaProfile
            {
                Id = "general-model-qa",
                Name = "General Model QA",
                Description = "Baseline model data checks.",
                ScoreWeights = new ScoreWeights(),
                Rules = new List<RuleDefinition>
                {
                    new RuleDefinition
                    {
                        Id = "rule-mark-required",
                        Name = "Mark required",
                        CategoryFilter = "Doors",
                        ParameterName = "Mark",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Error,
                        Message = "Door Mark is required.",
                        FixSuggestion = "Fill Mark with the project door identifier.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    }
                }
            };
        }
    }
}
