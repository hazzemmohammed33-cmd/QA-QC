using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Tests.Rules
{
    internal static class RuleTestData
    {
        public static ElementSnapshot Snapshot(string category = "Doors")
        {
            return new ElementSnapshot
            {
                ElementId = 42,
                UniqueId = "element-unique-id-42",
                Category = category,
                FamilyName = "Door Family",
                TypeName = "Single Flush",
                Name = "Door 01"
            };
        }

        public static RuleDefinition Rule(RuleOperator ruleOperator, string parameterName = "Mark")
        {
            return new RuleDefinition
            {
                Id = "rule-" + ruleOperator.ToString().ToLowerInvariant(),
                Name = ruleOperator + " rule",
                CategoryFilter = "Doors",
                ParameterName = parameterName,
                Operator = ruleOperator,
                Severity = IssueSeverity.Error,
                Message = "Validation failed.",
                FixSuggestion = "Fix the value.",
                AssignedDiscipline = IssueDiscipline.Architecture
            };
        }
    }
}
