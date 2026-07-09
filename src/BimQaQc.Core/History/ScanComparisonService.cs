using System;
using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.History
{
    public static class ScanComparisonService
    {
        public static ScanComparisonResult Compare(ScanResult? previous, ScanResult current)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            var currentFingerprints = GetFingerprints(current.Issues);
            if (previous == null)
            {
                return new ScanComparisonResult
                {
                    HasPreviousScan = false,
                    PreviousIssueCount = 0,
                    CurrentIssueCount = currentFingerprints.Count,
                    FixedCount = 0,
                    NewCount = currentFingerprints.Count,
                    RemainingCount = 0,
                    RepeatedCount = 0,
                    ScoreDelta = 0,
                    NewFingerprints = currentFingerprints.OrderBy(value => value).ToList()
                };
            }

            var previousFingerprints = GetFingerprints(previous.Issues);
            var fixedFingerprints = previousFingerprints.Except(currentFingerprints, StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToList();
            var newFingerprints = currentFingerprints.Except(previousFingerprints, StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToList();
            var remainingFingerprints = previousFingerprints.Intersect(currentFingerprints, StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToList();

            return new ScanComparisonResult
            {
                HasPreviousScan = true,
                PreviousIssueCount = previousFingerprints.Count,
                CurrentIssueCount = currentFingerprints.Count,
                FixedCount = fixedFingerprints.Count,
                NewCount = newFingerprints.Count,
                RemainingCount = remainingFingerprints.Count,
                RepeatedCount = remainingFingerprints.Count,
                ScoreDelta = (current.HealthScore?.OverallScore ?? 0) - (previous.HealthScore?.OverallScore ?? 0),
                FixedFingerprints = fixedFingerprints,
                NewFingerprints = newFingerprints,
                RemainingFingerprints = remainingFingerprints,
                RepeatedFingerprints = remainingFingerprints.ToList()
            };
        }

        private static HashSet<string> GetFingerprints(IEnumerable<QaIssue>? issues)
        {
            return new HashSet<string>(
                (issues ?? Enumerable.Empty<QaIssue>())
                .Select(issue => issue.Fingerprint)
                .Where(fingerprint => !string.IsNullOrWhiteSpace(fingerprint))
                .Select(fingerprint => fingerprint.Trim()),
                StringComparer.OrdinalIgnoreCase);
        }
    }
}
