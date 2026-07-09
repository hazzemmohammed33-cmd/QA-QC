using System;
using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class NamingConventionRule : IRule
    {
        public IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)
        {
            var value = RuleValue.Normalize(RuleValue.Get(snapshot, definition));
            var expected = RuleValue.Normalize(definition.ExpectedValue);

            if (RuleValue.IsMissing(value) || RuleValue.IsMissing(expected))
            {
                return RuleIssueFactory.CreateIssue(snapshot, definition);
            }

            var isValid = definition.Operator == RuleOperator.StartsWith
                ? value.StartsWith(expected, StringComparison.OrdinalIgnoreCase)
                : value.IndexOf(expected, StringComparison.OrdinalIgnoreCase) >= 0;

            return isValid ? RuleIssueFactory.NoIssues : RuleIssueFactory.CreateIssue(snapshot, definition);
        }
    }
}
