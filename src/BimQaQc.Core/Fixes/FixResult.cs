namespace BimQaQc.Core.Fixes
{
    public sealed class FixResult
    {
        public string IssueId { get; set; } = string.Empty;

        public long ElementId { get; set; }

        public bool Success { get; set; }

        public bool Skipped { get; set; }

        public string Message { get; set; } = string.Empty;

        public static FixResult Applied(FixPreview preview, string message)
        {
            return new FixResult
            {
                IssueId = preview?.IssueId ?? string.Empty,
                ElementId = preview?.ElementId ?? 0,
                Success = true,
                Message = message
            };
        }

        public static FixResult Skip(FixPreview? preview, string message)
        {
            return new FixResult
            {
                IssueId = preview?.IssueId ?? string.Empty,
                ElementId = preview?.ElementId ?? 0,
                Skipped = true,
                Message = message
            };
        }

        public static FixResult Fail(FixPreview? preview, string message)
        {
            return new FixResult
            {
                IssueId = preview?.IssueId ?? string.Empty,
                ElementId = preview?.ElementId ?? 0,
                Message = message
            };
        }
    }
}
