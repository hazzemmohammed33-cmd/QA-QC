using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class RegexRuleTests
    {
        [Fact]
        public void Evaluate_ReturnsNoIssueWhenValueMatchesPattern()
        {
            var snapshot = RuleTestData.Snapshot("Sheets");
            snapshot.Parameters["Sheet Number"] = "A-101";
            var definition = RuleTestData.Rule(RuleOperator.RegexMatch, "Sheet Number");
            definition.ExpectedValue = "^[A-Z]{1,3}-\\d{3}$";

            var issues = new RegexRule().Evaluate(snapshot, definition);

            issues.Should().BeEmpty();
        }

        [Fact]
        public void Evaluate_ReturnsIssueWhenValueDoesNotMatchPattern()
        {
            var snapshot = RuleTestData.Snapshot("Sheets");
            snapshot.Parameters["Sheet Number"] = "A101";
            var definition = RuleTestData.Rule(RuleOperator.RegexMatch, "Sheet Number");
            definition.ExpectedValue = "^[A-Z]{1,3}-\\d{3}$";

            var issues = new RegexRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
        }
    }
}
