using System;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Fixes
{
    public abstract class TextFixProviderBase : IFixProvider
    {
        public abstract bool CanFix(QaIssue issue);

        public abstract FixPreview GeneratePreview(QaIssue issue, ElementSnapshot snapshot);

        public FixResult Apply(FixPreview preview)
        {
            if (preview == null)
            {
                return FixResult.Fail(null, "Fix preview is required.");
            }

            if (string.IsNullOrWhiteSpace(preview.ParameterName))
            {
                return FixResult.Skip(preview, "Parameter name is required.");
            }

            if (string.Equals(preview.OldValue, preview.NewValue, StringComparison.Ordinal))
            {
                return FixResult.Skip(preview, "No change is required.");
            }

            if (string.IsNullOrWhiteSpace(preview.NewValue))
            {
                return FixResult.Skip(preview, "New value is empty.");
            }

            return FixResult.Applied(preview, "Fix preview is valid.");
        }

        protected static FixPreview BuildPreview(
            QaIssue issue,
            ElementSnapshot snapshot,
            string? oldValue,
            string? newValue,
            string description)
        {
            issue = issue ?? throw new ArgumentNullException(nameof(issue));

            return new FixPreview
            {
                IssueId = issue.Id,
                RuleId = issue.RuleId,
                Fingerprint = issue.Fingerprint,
                ElementId = issue.ElementId > 0 ? issue.ElementId : snapshot?.ElementId ?? 0,
                UniqueId = string.IsNullOrWhiteSpace(issue.UniqueId) ? snapshot?.UniqueId ?? string.Empty : issue.UniqueId,
                IssueTitle = issue.Title,
                ParameterName = issue.ParameterName,
                OldValue = oldValue,
                NewValue = newValue,
                FixDescription = description
            };
        }

        protected static string? ReadIssueParameter(QaIssue issue, ElementSnapshot snapshot)
        {
            if (issue == null || snapshot == null || string.IsNullOrWhiteSpace(issue.ParameterName))
            {
                return null;
            }

            return snapshot.GetParameter(issue.ParameterName);
        }

        protected static bool Mentions(QaIssue issue, params string[] terms)
        {
            if (issue == null || terms == null)
            {
                return false;
            }

            var text = string.Join(
                " ",
                issue.Title ?? string.Empty,
                issue.Message ?? string.Empty,
                issue.FixSuggestion ?? string.Empty);

            foreach (var term in terms)
            {
                if (!string.IsNullOrWhiteSpace(term) &&
                    text.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
