using System;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Fixes
{
    public sealed class TrimSpacesFixProvider : TextFixProviderBase
    {
        public override bool CanFix(QaIssue issue)
        {
            return issue != null &&
                   !string.IsNullOrWhiteSpace(issue.ParameterName) &&
                   Mentions(issue, "trim", "space", "whitespace");
        }

        public override FixPreview GeneratePreview(QaIssue issue, ElementSnapshot snapshot)
        {
            if (issue == null)
            {
                throw new ArgumentNullException(nameof(issue));
            }

            var oldValue = ReadIssueParameter(issue, snapshot);
            var newValue = oldValue?.Trim();

            return BuildPreview(
                issue,
                snapshot,
                oldValue,
                newValue,
                "Trim leading and trailing spaces from " + issue.ParameterName + ".");
        }
    }
}
