using BimQaQc.Core.Issues;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Issues
{
    public sealed class IssueFingerprintTests
    {
        [Fact]
        public void Create_IsDeterministicForSameRuleElementAndParameter()
        {
            var first = IssueFingerprint.Create("rule-mark-required", "abc-123", "Mark");
            var second = IssueFingerprint.Create("rule-mark-required", "abc-123", "Mark");

            second.Should().Be(first);
            first.Should().HaveLength(64);
        }

        [Fact]
        public void Create_NormalizesWhitespaceAndCase()
        {
            var first = IssueFingerprint.Create(" RULE-MARK-REQUIRED ", " ABC-123 ", " Mark ");
            var second = IssueFingerprint.Create("rule-mark-required", "abc-123", "mark");

            second.Should().Be(first);
        }
    }
}
