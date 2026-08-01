using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Issues
{
    public sealed class IssueGroupingServiceTests
    {
        [Fact]
        public void Group_GroupsRepeatedIssuesByRuleSeverityCategoryParameterAndStatus()
        {
            var issues = Enumerable.Range(1, 25)
                .Select(index => new QaIssue
                {
                    RuleId = "coord-workset-model-elements",
                    Title = "Model element workset required",
                    Severity = IssueSeverity.Info,
                    Category = index % 2 == 0 ? "Balusters" : "Balusters",
                    ParameterName = "Workset",
                    Status = IssueStatus.Open,
                    AssignedDiscipline = IssueDiscipline.BimCoordination,
                    ElementId = 600000 + index
                })
                .ToList();

            var groups = IssueGroupingService.Group(issues);

            groups.Should().ContainSingle();
            var group = groups[0];
            group.Count.Should().Be(25);
            group.Title.Should().Be("Model element workset required");
            group.Severity.Should().Be(IssueSeverity.Info);
            group.ParameterName.Should().Be("Workset");
            group.SampleElementIds.Should().HaveCount(5);
            group.SummaryText.Should().Contain("25 elements");
        }

        [Fact]
        public void Group_KeepsDifferentSeveritiesAndRulesSeparate()
        {
            var issues = new List<QaIssue>
            {
                Issue("rule-a", IssueSeverity.Error),
                Issue("rule-a", IssueSeverity.Warning),
                Issue("rule-b", IssueSeverity.Error)
            };

            var groups = IssueGroupingService.Group(issues);

            groups.Should().HaveCount(3);
        }

        [Fact]
        public void Group_ProvidesStableKeysAndReadableDetailsForRepeatedTitles()
        {
            var issues = new[]
            {
                Issue("gen-type-name-required", IssueSeverity.Warning, "Doors", "Type Name"),
                Issue("gen-type-name-required", IssueSeverity.Warning, "Walls", "Type Name")
            };

            var groups = IssueGroupingService.Group(issues);

            groups.Should().HaveCount(2);
            groups.Select(group => group.Key).Should().OnlyHaveUniqueItems();
            groups.Select(group => group.DetailText)
                .Should()
                .Contain(new[]
                {
                    "Category: Doors | Parameter: Type Name | Status: Open | Discipline: Architecture",
                    "Category: Walls | Parameter: Type Name | Status: Open | Discipline: Architecture"
                });
            IssueGroupingService.BuildGroupKey(issues[0]).Should().Be(groups[0].Key);
        }

        private static QaIssue Issue(string ruleId, IssueSeverity severity)
        {
            return Issue(ruleId, severity, "Doors", "Mark");
        }

        private static QaIssue Issue(string ruleId, IssueSeverity severity, string category, string parameterName)
        {
            return new QaIssue
            {
                RuleId = ruleId,
                Title = ruleId,
                Severity = severity,
                Category = category,
                ParameterName = parameterName,
                Status = IssueStatus.Open,
                AssignedDiscipline = IssueDiscipline.Architecture,
                ElementId = 1
            };
        }
    }
}
