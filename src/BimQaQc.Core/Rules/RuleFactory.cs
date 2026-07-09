using System;
using BimQaQc.Core.Profiles;

namespace BimQaQc.Core.Rules
{
    public static class RuleFactory
    {
        public static IRule Create(RuleOperator ruleOperator)
        {
            switch (ruleOperator)
            {
                case RuleOperator.NotEmpty:
                    return new RequiredParameterRule();
                case RuleOperator.StartsWith:
                case RuleOperator.Contains:
                    return new NamingConventionRule();
                case RuleOperator.InAllowedValues:
                case RuleOperator.Equals:
                case RuleOperator.NotEquals:
                    return new AllowedValuesRule();
                case RuleOperator.NumericGreaterThan:
                case RuleOperator.NumericLessThan:
                    return new NumericRangeRule();
                case RuleOperator.RegexMatch:
                    return new RegexRule();
                default:
                    throw new NotSupportedException("Rule operator is not supported: " + ruleOperator);
            }
        }
    }
}
