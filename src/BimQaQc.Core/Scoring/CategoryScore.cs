namespace BimQaQc.Core.Scoring
{
    public sealed class CategoryScore
    {
        public string Category { get; set; } = string.Empty;

        public int Score { get; set; } = 100;

        public int ErrorCount { get; set; }

        public int WarningCount { get; set; }

        public int InfoCount { get; set; }
    }
}
