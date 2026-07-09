using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class NumericRangeRuleTests
    {
        [Fact]
        public void Evaluate_GreaterThanReturnsIssueWhenValueIsTooSmall()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Area"] = "9.5";
            var definition = RuleTestData.Rule(RuleOperator.NumericGreaterThan, "Area");
            definition.ExpectedValue = "10";

            var issues = new NumericRangeRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }

        [Fact]
        public void Evaluate_LessThanReturnsNoIssueWhenValueIsBelowLimit()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Height"] = "2.8";
            var definition = RuleTestData.Rule(RuleOperator.NumericLessThan, "Height");
            definition.ExpectedValue = "3.0";

            var issues = new NumericRangeRule().Evaluate(snapshot, definition);

            issues.Should().BeEmpty();
        }

        [Fact]
        public void Evaluate_ReturnsIssueWhenValueIsNotNumeric()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Height"] = "not-a-number";
            var definition = RuleTestData.Rule(RuleOperator.NumericLessThan, "Height");
            definition.ExpectedValue = "3.0";

            var issues = new NumericRangeRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }
    }
}
