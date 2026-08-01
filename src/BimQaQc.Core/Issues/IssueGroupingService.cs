using System;
using System.Collections.Generic;
using System.Linq;

namespace BimQaQc.Core.Issues
{
    public static class IssueGroupingService
    {
        public static IReadOnlyList<IssueGroupSummary> Group(IEnumerable<QaIssue> issues)
        {
            return (issues ?? Enumerable.Empty<QaIssue>())
                .GroupBy(BuildGroupKey, StringComparer.OrdinalIgnoreCase)
                .Select(group =>
                {
                    var first = group.First();
                    return new IssueGroupSummary
                    {
                        Key = group.Key,
                        RuleId = first.RuleId,
                        Title = first.Title,
                        Severity = first.Severity,
                        Category = first.Category,
                        ParameterName = first.ParameterName,
                        Status = first.Status,
                        Discipline = first.AssignedDiscipline,
                        Count = group.Count(),
                        SampleElementIds = group
                            .Select(issue => issue.ElementId)
                            .Where(elementId => elementId > 0)
                            .Distinct()
                            .Take(5)
                            .ToList()
                    };
                })
                .OrderBy(summary => SeverityRank(summary.Severity))
                .ThenByDescending(summary => summary.Count)
                .ThenBy(summary => summary.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static string BuildGroupKey(QaIssue issue)
        {
            return string.Join("|", new[]
            {
                issue?.RuleId ?? string.Empty,
                issue?.Title ?? string.Empty,
                issue?.Severity.ToString() ?? string.Empty,
                issue?.Category ?? string.Empty,
                issue?.ParameterName ?? string.Empty,
                issue?.Status.ToString() ?? string.Empty,
                issue?.AssignedDiscipline.ToString() ?? string.Empty
            });
        }

        private static int SeverityRank(IssueSeverity severity)
        {
            return severity == IssueSeverity.Error
                ? 0
                : severity == IssueSeverity.Warning
                    ? 1
                    : 2;
        }
    }
}
