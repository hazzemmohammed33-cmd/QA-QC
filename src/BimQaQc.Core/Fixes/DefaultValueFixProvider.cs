using System;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Fixes
{
    public sealed class DefaultValueFixProvider : TextFixProviderBase
    {
        private readonly string _defaultValue;

        public DefaultValueFixProvider(string defaultValue = "PENDING_REVIEW")
        {
            _defaultValue = string.IsNullOrWhiteSpace(defaultValue)
                ? "PENDING_REVIEW"
                : defaultValue.Trim();
        }

        public override bool CanFix(QaIssue issue)
        {
            return issue != null &&
                   !string.IsNullOrWhiteSpace(issue.ParameterName) &&
                   Mentions(issue, "default", "fill", "empty", "n/a", "pending");
        }

        public override FixPreview GeneratePreview(QaIssue issue, ElementSnapshot snapshot)
        {
            if (issue == null)
            {
                throw new ArgumentNullException(nameof(issue));
            }

            var oldValue = ReadIssueParameter(issue, snapshot);
            var newValue = string.IsNullOrWhiteSpace(oldValue)
                ? _defaultValue
                : oldValue;

            return BuildPreview(
                issue,
                snapshot,
                oldValue,
                newValue,
                "Apply default value to " + issue.ParameterName + ".");
        }
    }
}
