using System.Collections.Generic;

namespace BimQaQc.Core.History
{
    public sealed class ScanComparisonResult
    {
        public bool HasPreviousScan { get; set; }

        public int PreviousIssueCount { get; set; }

        public int CurrentIssueCount { get; set; }

        public int FixedCount { get; set; }

        public int NewCount { get; set; }

        public int RemainingCount { get; set; }

        public int RepeatedCount { get; set; }

        public int ScoreDelta { get; set; }

        public List<string> FixedFingerprints { get; set; } = new List<string>();

        public List<string> NewFingerprints { get; set; } = new List<string>();

        public List<string> RemainingFingerprints { get; set; } = new List<string>();

        public List<string> RepeatedFingerprints { get; set; } = new List<string>();
    }
}
