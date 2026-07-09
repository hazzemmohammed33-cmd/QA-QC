using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class RegexRule : IRule
    {
        public IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)
        {
            var value = RuleValue.Normalize(RuleValue.Get(snapshot, definition));
            var pattern = definition.ExpectedValue;

            if (RuleValue.IsMissing(value) || string.IsNullOrWhiteSpace(pattern))
            {
                return RuleIssueFactory.CreateIssue(snapshot, definition);
            }

            try
            {
                return Regex.IsMatch(value, pattern)
                    ? RuleIssueFactory.NoIssues
                    : RuleIssueFactory.CreateIssue(snapshot, definition);
            }
            catch (ArgumentException)
            {
                return RuleIssueFactory.CreateIssue(snapshot, definition);
            }
        }
    }
}
