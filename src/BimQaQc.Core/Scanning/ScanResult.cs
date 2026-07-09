using System;
using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scoring;

namespace BimQaQc.Core.Scanning
{
    public sealed class ScanResult
    {
        public string ScanId { get; set; } = Guid.NewGuid().ToString("N");

        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

        public string ProfileId { get; set; } = string.Empty;

        public string ProfileName { get; set; } = string.Empty;

        public ScanScope Scope { get; set; }

        public List<QaIssue> Issues { get; set; } = new List<QaIssue>();

        public int ElementCount { get; set; }

        public TimeSpan Duration { get; set; }

        public ModelHealthScore HealthScore { get; set; } = new ModelHealthScore();
    }
}
