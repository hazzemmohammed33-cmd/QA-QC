using System.Collections.Generic;
using BimQaQc.Core.Issues;

namespace BimQaQc.Core.Profiles
{
    public sealed class RuleDefinition
    {
        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;

        public string CategoryFilter { get; set; } = string.Empty;

        public string ParameterName { get; set; } = string.Empty;

        public RuleOperator Operator { get; set; }

        public string? ExpectedValue { get; set; }

        public List<string> AllowedValues { get; set; } = new List<string>();

        public IssueSeverity Severity { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? FixSuggestion { get; set; }

        public IssueDiscipline AssignedDiscipline { get; set; }
    }
}
