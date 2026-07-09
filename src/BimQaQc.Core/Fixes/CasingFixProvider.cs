using System.Globalization;
using System;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Fixes
{
    public sealed class CasingFixProvider : TextFixProviderBase
    {
        public override bool CanFix(QaIssue issue)
        {
            return issue != null &&
                   !string.IsNullOrWhiteSpace(issue.ParameterName) &&
                   Mentions(issue, "upper case", "uppercase", "lower case", "lowercase", "title case", "case");
        }

        public override FixPreview GeneratePreview(QaIssue issue, ElementSnapshot snapshot)
        {
            if (issue == null)
            {
                throw new ArgumentNullException(nameof(issue));
            }

            var oldValue = ReadIssueParameter(issue, snapshot);
            var newValue = ConvertCase(oldValue, issue.FixSuggestion ?? issue.Message ?? string.Empty);

            return BuildPreview(
                issue,
                snapshot,
                oldValue,
                newValue,
                "Convert " + issue.ParameterName + " case.");
        }

        private static string? ConvertCase(string? value, string instruction)
        {
            if (value == null)
            {
                return null;
            }

            if (instruction.IndexOf("upper", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return value.ToUpperInvariant();
            }

            if (instruction.IndexOf("lower", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return value.ToLowerInvariant();
            }

            var lower = value.ToLowerInvariant();
            return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(lower);
        }
    }
}
