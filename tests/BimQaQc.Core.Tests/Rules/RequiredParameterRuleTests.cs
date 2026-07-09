using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class RequiredParameterRuleTests
    {
        [Fact]
        public void Evaluate_ReturnsIssueWhenParameterIsMissing()
        {
            var snapshot = RuleTestData.Snapshot();
            var definition = RuleTestData.Rule(RuleOperator.NotEmpty);

            var issues = new RequiredParameterRule().Evaluate(snapshot, definition);

            issues.Should().ContainSingle();
            issues[0].ParameterName.Should().Be("Mark");
            issues[0].Fingerprint.Should().HaveLength(64);
        }

        [Fact]
        public void Evaluate_ReturnsIssueWhenParameterIsWhitespace()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Mark"] = "   ";

            var issues = new RequiredParameterRule().Evaluate(snapshot, RuleTestData.Rule(RuleOperator.NotEmpty));

            issues.Should().ContainSingle();
        }

        [Fact]
        public void Evaluate_ReturnsNoIssueWhenParameterHasValue()
        {
            var snapshot = RuleTestData.Snapshot();
            snapshot.Parameters["Mark"] = "D-001";

            var issues = new RequiredParameterRule().Evaluate(snapshot, RuleTestData.Rule(RuleOperator.NotEmpty));

            issues.Should().BeEmpty();
        }
    }
}
