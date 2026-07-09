using System.Collections.Generic;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public interface IRule
    {
        IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition);
    }
}
