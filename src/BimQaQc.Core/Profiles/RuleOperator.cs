namespace BimQaQc.Core.Profiles
{
    public enum RuleOperator
    {
        NotEmpty,
        Equals,
        NotEquals,
        Contains,
        StartsWith,
        RegexMatch,
        InAllowedValues,
        NumericGreaterThan,
        NumericLessThan
    }
}
