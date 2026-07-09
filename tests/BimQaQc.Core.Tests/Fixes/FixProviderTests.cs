using System.Collections.Generic;
using BimQaQc.Core.Fixes;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Fixes
{
    public sealed class FixProviderTests
    {
        [Fact]
        public void TrimSpacesFixProvider_GeneratesPreviewWithTrimmedText()
        {
            var issue = Issue("Room Name", "Trim leading and trailing spaces.");
            var snapshot = Snapshot("Room Name", "  Lobby  ");

            var preview = new TrimSpacesFixProvider().GeneratePreview(issue, snapshot);

            preview.IssueId.Should().Be(issue.Id);
            preview.ElementId.Should().Be(42);
            preview.ParameterName.Should().Be("Room Name");
            preview.OldValue.Should().Be("  Lobby  ");
            preview.NewValue.Should().Be("Lobby");
            preview.FixDescription.Should().Contain("Trim");
        }

        [Theory]
        [InlineData("Convert value to UPPER CASE.", "lower lobby", "LOWER LOBBY")]
        [InlineData("Convert value to lower case.", "LOBBY LEVEL", "lobby level")]
        [InlineData("Convert value to Title Case.", "main lobby", "Main Lobby")]
        public void CasingFixProvider_GeneratesPreviewForRequestedCasing(string suggestion, string oldValue, string expected)
        {
            var issue = Issue("Name", suggestion);
            var snapshot = Snapshot("Name", oldValue);

            var preview = new CasingFixProvider().GeneratePreview(issue, snapshot);

            preview.OldValue.Should().Be(oldValue);
            preview.NewValue.Should().Be(expected);
            preview.FixDescription.Should().Contain("case");
        }

        [Fact]
        public void DefaultValueFixProvider_GeneratesPreviewForEmptyValue()
        {
            var issue = Issue("Asset Tag", "Fill empty values with N/A.");
            var snapshot = Snapshot("Asset Tag", " ");

            var preview = new DefaultValueFixProvider("N/A").GeneratePreview(issue, snapshot);

            preview.OldValue.Should().Be(" ");
            preview.NewValue.Should().Be("N/A");
            preview.FixDescription.Should().Contain("default");
        }

        [Fact]
        public void Apply_ReturnsSkippedWhenPreviewHasNoChange()
        {
            var preview = new FixPreview
            {
                IssueId = "issue-1",
                ElementId = 42,
                ParameterName = "Mark",
                OldValue = "A-101",
                NewValue = "A-101"
            };

            var result = new TrimSpacesFixProvider().Apply(preview);

            result.Success.Should().BeFalse();
            result.Skipped.Should().BeTrue();
            result.Message.Should().Contain("No change");
        }

        private static QaIssue Issue(string parameterName, string fixSuggestion)
        {
            return new QaIssue
            {
                Id = "issue-1",
                RuleId = "rule-1",
                Fingerprint = "fingerprint-1",
                ElementId = 42,
                UniqueId = "unique-42",
                ParameterName = parameterName,
                Title = parameterName + " issue",
                Message = parameterName + " needs review.",
                FixSuggestion = fixSuggestion,
                AssignedDiscipline = IssueDiscipline.Architecture
            };
        }

        private static ElementSnapshot Snapshot(string parameterName, string? value)
        {
            return new ElementSnapshot
            {
                ElementId = 42,
                UniqueId = "unique-42",
                Parameters = new Dictionary<string, string?>
                {
                    [parameterName] = value
                }
            };
        }
    }
}
