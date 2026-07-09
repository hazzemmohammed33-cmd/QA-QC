using System;

namespace BimQaQc.Core.Issues
{
    public sealed class QaIssue
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        public string Fingerprint { get; set; } = string.Empty;

        public string RuleId { get; set; } = string.Empty;

        public IssueSeverity Severity { get; set; }

        public IssueStatus Status { get; set; } = IssueStatus.Open;

        public long ElementId { get; set; }

        public string UniqueId { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Family { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string ParameterName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? FixSuggestion { get; set; }

        public string Note { get; set; } = string.Empty;

        public IssueDiscipline AssignedDiscipline { get; set; }

        public string? AssignedTo { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAtUtc { get; set; }
    }
}
