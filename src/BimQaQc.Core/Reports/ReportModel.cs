using System;
using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;

namespace BimQaQc.Core.Reports
{
    public sealed class ReportModel
    {
        public string ProjectName { get; set; } = "Unknown";

        public string FileName { get; set; } = "Unknown";

        public string RevitVersion { get; set; } = "Unknown";

        public string ProfileId { get; set; } = string.Empty;

        public string ProfileName { get; set; } = string.Empty;

        public ScanScope Scope { get; set; }

        public string ScanId { get; set; } = string.Empty;

        public DateTime ScanTimestampUtc { get; set; } = DateTime.UtcNow;

        public int ElementCount { get; set; }

        public ModelHealthScore HealthScore { get; set; } = new ModelHealthScore();

        public List<ReportSeveritySummary> SeveritySummary { get; set; } = new List<ReportSeveritySummary>();

        public List<ReportCategorySummary> CategorySummary { get; set; } = new List<ReportCategorySummary>();

        public List<ReportRuleSummary> TopRepeatedRules { get; set; } = new List<ReportRuleSummary>();

        public List<QaIssue> Issues { get; set; } = new List<QaIssue>();

        public static ReportModel FromScanResult(
            ScanResult scanResult,
            string? projectName,
            string? fileName,
            string? revitVersion)
        {
            if (scanResult == null)
            {
                throw new ArgumentNullException(nameof(scanResult));
            }

            var issues = scanResult.Issues ?? new List<QaIssue>();
            return new ReportModel
            {
                ProjectName = Normalize(projectName),
                FileName = Normalize(fileName),
                RevitVersion = Normalize(revitVersion),
                ProfileId = scanResult.ProfileId ?? string.Empty,
                ProfileName = scanResult.ProfileName ?? string.Empty,
                Scope = scanResult.Scope,
                ScanId = scanResult.ScanId ?? string.Empty,
                ScanTimestampUtc = scanResult.TimestampUtc,
                ElementCount = scanResult.ElementCount,
                HealthScore = scanResult.HealthScore ?? new ModelHealthScore(),
                Issues = issues.ToList(),
                SeveritySummary = BuildSeveritySummary(issues),
                CategorySummary = BuildCategorySummary(issues, scanResult.HealthScore),
                TopRepeatedRules = BuildRuleSummary(issues)
            };
        }

        private static string Normalize(string? value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrWhiteSpace(trimmed) ? "Unknown" : trimmed!;
        }

        private static List<ReportSeveritySummary> BuildSeveritySummary(IEnumerable<QaIssue> issues)
        {
            var materialized = issues.ToList();
            return Enum.GetValues(typeof(IssueSeverity))
                .Cast<IssueSeverity>()
                .Select(severity => new ReportSeveritySummary
                {
                    Severity = severity.ToString(),
                    Count = materialized.Count(issue => issue.Severity == severity)
                })
                .ToList();
        }

        private static List<ReportCategorySummary> BuildCategorySummary(
            IEnumerable<QaIssue> issues,
            ModelHealthScore? healthScore)
        {
            var categoryScores = (healthScore?.CategoryScores ?? new List<CategoryScore>())
                .Where(score => !string.IsNullOrWhiteSpace(score.Category))
                .ToDictionary(score => score.Category, score => score.Score, StringComparer.OrdinalIgnoreCase);

            return issues
                .GroupBy(issue => string.IsNullOrWhiteSpace(issue.Category) ? "Uncategorized" : issue.Category)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Select(group => new ReportCategorySummary
                {
                    Category = group.Key,
                    IssueCount = group.Count(),
                    ErrorCount = group.Count(issue => issue.Severity == IssueSeverity.Error),
                    WarningCount = group.Count(issue => issue.Severity == IssueSeverity.Warning),
                    InfoCount = group.Count(issue => issue.Severity == IssueSeverity.Info),
                    Score = categoryScores.TryGetValue(group.Key, out var score) ? score : 100
                })
                .ToList();
        }

        private static List<ReportRuleSummary> BuildRuleSummary(IEnumerable<QaIssue> issues)
        {
            return issues
                .GroupBy(issue => string.IsNullOrWhiteSpace(issue.RuleId) ? "Unspecified" : issue.RuleId)
                .OrderByDescending(group => group.Count())
                .ThenBy(group => group.Key)
                .Take(10)
                .Select(group => new ReportRuleSummary
                {
                    RuleId = group.Key,
                    Count = group.Count(),
                    ErrorCount = group.Count(issue => issue.Severity == IssueSeverity.Error),
                    WarningCount = group.Count(issue => issue.Severity == IssueSeverity.Warning),
                    InfoCount = group.Count(issue => issue.Severity == IssueSeverity.Info)
                })
                .ToList();
        }
    }

    public sealed class ReportSeveritySummary
    {
        public string Severity { get; set; } = string.Empty;

        public int Count { get; set; }
    }

    public sealed class ReportCategorySummary
    {
        public string Category { get; set; } = string.Empty;

        public int IssueCount { get; set; }

        public int ErrorCount { get; set; }

        public int WarningCount { get; set; }

        public int InfoCount { get; set; }

        public int Score { get; set; } = 100;
    }

    public sealed class ReportRuleSummary
    {
        public string RuleId { get; set; } = string.Empty;

        public int Count { get; set; }

        public int ErrorCount { get; set; }

        public int WarningCount { get; set; }

        public int InfoCount { get; set; }
    }
}
