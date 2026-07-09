using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Rules
{
    public sealed class RuleFactoryTests
    {
        [Theory]
        [InlineData(RuleOperator.NotEmpty, typeof(RequiredParameterRule))]
        [InlineData(RuleOperator.StartsWith, typeof(NamingConventionRule))]
        [InlineData(RuleOperator.Contains, typeof(NamingConventionRule))]
        [InlineData(RuleOperator.InAllowedValues, typeof(AllowedValuesRule))]
        [InlineData(RuleOperator.Equals, typeof(AllowedValuesRule))]
        [InlineData(RuleOperator.NotEquals, typeof(AllowedValuesRule))]
        [InlineData(RuleOperator.NumericGreaterThan, typeof(NumericRangeRule))]
        [InlineData(RuleOperator.NumericLessThan, typeof(NumericRangeRule))]
        [InlineData(RuleOperator.RegexMatch, typeof(RegexRule))]
        public void Create_MapsOperatorsToStrategies(RuleOperator ruleOperator, System.Type expectedType)
        {
            RuleFactory.Create(ruleOperator).Should().BeOfType(expectedType);
        }
    }
}
