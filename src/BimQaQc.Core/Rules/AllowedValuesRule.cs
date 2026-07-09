using System;
using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class AllowedValuesRule : IRule
    {
        public IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)
        {
            var value = RuleValue.Normalize(RuleValue.Get(snapshot, definition));
            if (RuleValue.IsMissing(value))
            {
                return RuleIssueFactory.CreateIssue(snapshot, definition);
            }

            bool isValid;
            switch (definition.Operator)
            {
                case RuleOperator.Equals:
                    isValid = string.Equals(value, RuleValue.Normalize(definition.ExpectedValue), StringComparison.OrdinalIgnoreCase);
                    break;
                case RuleOperator.NotEquals:
                    isValid = !string.Equals(value, RuleValue.Normalize(definition.ExpectedValue), StringComparison.OrdinalIgnoreCase);
                    break;
                case RuleOperator.InAllowedValues:
                    isValid = definition.AllowedValues != null &&
                              definition.AllowedValues.Any(allowed =>
                                  string.Equals(value, RuleValue.Normalize(allowed), StringComparison.OrdinalIgnoreCase));
                    break;
                default:
                    isValid = false;
                    break;
            }

            return isValid ? RuleIssueFactory.NoIssues : RuleIssueFactory.CreateIssue(snapshot, definition);
        }
    }
}
