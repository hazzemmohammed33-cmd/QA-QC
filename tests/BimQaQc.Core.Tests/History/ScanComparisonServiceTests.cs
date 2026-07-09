using System;
using System.Linq;
using BimQaQc.Core.History;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.History
{
    public sealed class ScanComparisonServiceTests
    {
        [Fact]
        public void Compare_CalculatesFixedNewRemainingRepeatedAndScoreDelta()
        {
            var previous = CreateScan(75, "fixed", "remaining");
            var current = CreateScan(82, "remaining", "new");

            var result = ScanComparisonService.Compare(previous, current);

            result.HasPreviousScan.Should().BeTrue();
            result.PreviousIssueCount.Should().Be(2);
            result.CurrentIssueCount.Should().Be(2);
            result.FixedCount.Should().Be(1);
            result.NewCount.Should().Be(1);
            result.RemainingCount.Should().Be(1);
            result.RepeatedCount.Should().Be(1);
            result.ScoreDelta.Should().Be(7);
            result.FixedFingerprints.Should().ContainSingle().Which.Should().Be("fixed");
            result.NewFingerprints.Should().ContainSingle().Which.Should().Be("new");
            result.RemainingFingerprints.Should().ContainSingle().Which.Should().Be("remaining");
        }

        [Fact]
        public void Compare_TreatsFirstScanAsAllNewWithNoPreviousScan()
        {
            var current = CreateScan(91, "a", "b");

            var result = ScanComparisonService.Compare(null, current);

            result.HasPreviousScan.Should().BeFalse();
            result.PreviousIssueCount.Should().Be(0);
            result.CurrentIssueCount.Should().Be(2);
            result.FixedCount.Should().Be(0);
            result.NewCount.Should().Be(2);
            result.RemainingCount.Should().Be(0);
            result.RepeatedCount.Should().Be(0);
            result.ScoreDelta.Should().Be(0);
        }

        private static ScanResult CreateScan(int score, params string[] fingerprints)
        {
            var result = new ScanResult
            {
                ScanId = Guid.NewGuid().ToString("N"),
                TimestampUtc = DateTime.UtcNow,
                HealthScore = new ModelHealthScore { OverallScore = score }
            };

            foreach (var fingerprint in fingerprints)
            {
                result.Issues.Add(new QaIssue
                {
                    Fingerprint = fingerprint,
                    RuleId = "rule-" + fingerprint,
                    UniqueId = "uid-" + fingerprint,
                    ParameterName = "Mark",
                    Severity = IssueSeverity.Warning
                });
            }

            return result;
        }
    }
}
