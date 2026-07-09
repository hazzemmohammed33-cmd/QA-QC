using System.Collections.Generic;

namespace BimQaQc.Core.Profiles
{
    public sealed class QaProfile
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public List<RuleDefinition> Rules { get; set; } = new List<RuleDefinition>();

        public ScoreWeights ScoreWeights { get; set; } = new ScoreWeights();
    }
}
