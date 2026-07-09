using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class AllowedValuesRuleTests
    {
        [Fact]
        public void Evaluate_InAllowedValuesReturnsIssueWhenValueIsNotAllowed()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Fire Rating"] = "UNKNOWN";
            var definition = RuleTestData.Rule(RuleOperator.InAllowedValues, "Fire Rating");
            definition.AllowedValues.Add("FR30");
            definition.AllowedValues.Add("FR60");

            var issues = new AllowedValuesRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }

        [Fact]
        public void Evaluate_EqualsReturnsNoIssueWhenValuesMatchIgnoringCase()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Department"] = "architecture";
            var definition = RuleTestData.Rule(RuleOperator.Equals, "Department");
            definition.ExpectedValue = "Architecture";

            var issues = new AllowedValuesRule().Evaluate(snapshot, definition);

            issues.Should().BeEmpty();
        }

        [Fact]
        public void Evaluate_NotEqualsReturnsIssueWhenValuesMatch()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Status"] = "VOID";
            var definition = RuleTestData.Rule(RuleOperator.NotEquals, "Status");
            definition.ExpectedValue = "VOID";

            var issues = new AllowedValuesRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }
    }
}
