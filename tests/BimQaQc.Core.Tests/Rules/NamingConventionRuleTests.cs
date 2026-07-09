using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class NamingConventionRuleTests
    {
        [Fact]
        public void Evaluate_StartsWithReturnsIssueWhenValueHasWrongPrefix()
        {
            var snapshot = RuleTestData.Snapshot("Views");
            snapshot.Parameters["Name"] = "STR_L02_FloorPlan";
            var definition = RuleTestData.Rule(RuleOperator.StartsWith, "Name");
            definition.ExpectedValue = "ARC_";

            var issues = new NamingConventionRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }

        [Fact]
        public void Evaluate_ContainsReturnsNoIssueWhenValueContainsExpectedText()
        {
            var snapshot = RuleTestData.Snapshot("Views");
            snapshot.Parameters["Name"] = "ARC_L02_FloorPlan";
            var definition = RuleTestData.Rule(RuleOperator.Contains, "Name");
            definition.ExpectedValue = "Floor";

            var issues = new NamingConventionRule().Evaluate(snapshot, definition);

            issues.Should().BeEmpty();
        }
    }
}
