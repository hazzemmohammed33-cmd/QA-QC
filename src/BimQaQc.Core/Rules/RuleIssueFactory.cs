using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    internal static class RuleIssueFactory
    {
        public static IReadOnlyList<QaIssue> NoIssues { get; } = new List<QaIssue>();

        public static IReadOnlyList<QaIssue> CreateIssue(ElementSnapshot snapshot, RuleDefinition definition)
        {
            return new List<QaIssue>
            {
                new QaIssue
                {
                    Fingerprint = IssueFingerprint.Create(definition.Id, snapshot.UniqueId, definition.ParameterName),
                    RuleId = definition.Id,
                    Severity = definition.Severity,
                    Status = IssueStatus.Open,
                    ElementId = snapshot.ElementId,
                    UniqueId = snapshot.UniqueId,
                    Category = snapshot.Category,
                    Family = snapshot.FamilyName,
                    Type = snapshot.TypeName,
                    ParameterName = definition.ParameterName,
                    Title = definition.Name,
                    Message = definition.Message,
                    FixSuggestion = definition.FixSuggestion,
                    AssignedDiscipline = definition.AssignedDiscipline
                }
            };
        }
    }
}
