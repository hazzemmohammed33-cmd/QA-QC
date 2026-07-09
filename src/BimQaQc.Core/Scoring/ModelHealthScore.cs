using System.Collections.Generic;

namespace BimQaQc.Core.Scoring
{
    public sealed class ModelHealthScore
    {
        public int OverallScore { get; set; } = 100;

        public int DataCompleteness { get; set; } = 100;

        public int NamingCompliance { get; set; } = 100;

        public int DocumentationReadiness { get; set; } = 100;

        public int DeliveryReadiness { get; set; } = 100;

        public List<CategoryScore> CategoryScores { get; set; } = new List<CategoryScore>();
    }
}
