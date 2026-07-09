using System.Collections.Generic;
using System.Globalization;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class NumericRangeRule : IRule
    {
        public IReadOnlyList<QaIssue> Evaluate(ElementSnapshot snapshot, RuleDefinition definition)
        {
            var value = RuleValue.Normalize(RuleValue.Get(snapshot, definition));
            var expectedValue = RuleValue.Normalize(definition.ExpectedValue);

            if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var actual) ||
                !double.TryParse(expectedValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var expected))
            {
                return RuleIssueFactory.CreateIssue(snapshot, definition);
            }

            var isValid = definition.Operator == RuleOperator.NumericGreaterThan
                ? actual > expected
                : actual < expected;

            return isValid ? RuleIssueFactory.NoIssues : RuleIssueFactory.CreateIssue(snapshot, definition);
        }
    }
}
