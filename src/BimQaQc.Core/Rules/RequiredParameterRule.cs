using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class RequiredParameterRule : IRule
    {
        public IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)
        {
            var value = RuleValue.Get(snapshot, definition);
            return RuleValue.IsMissing(value)
                ? RuleIssueFactory.CreateIssue(snapshot, definition)
                : RuleIssueFactory.NoIssues;
        }
    }
}
