namespace BimQaQc.Core.Fixes
{
    public sealed class FixPreview
    {
        public string IssueId { get; set; } = string.Empty;

        public string RuleId { get; set; } = string.Empty;

        public string Fingerprint { get; set; } = string.Empty;

        public long ElementId { get; set; }

        public string UniqueId { get; set; } = string.Empty;

        public string IssueTitle { get; set; } = string.Empty;

        public string ParameterName { get; set; } = string.Empty;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        public string FixDescription { get; set; } = string.Empty;
    }
}
