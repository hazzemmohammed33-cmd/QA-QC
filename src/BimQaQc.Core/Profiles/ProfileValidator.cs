using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace BimQaQc.Core.Profiles
{
    public static class ProfileValidator
    {
        public static ProfileValidationResult Validate(QaProfile? profile)
        {
            var errors = new List<string>();

            if (profile == null)
            {
                errors.Add("Profile is required.");
                return new ProfileValidationResult(errors);
            }

            RequireText(profile.Id, "Profile Id", errors);
            RequireText(profile.Name, "Profile Name", errors);

            if (profile.Rules == null || profile.Rules.Count == 0)
            {
                errors.Add("Profile must contain at least one rule.");
                return new ProfileValidationResult(errors);
            }

            var ruleIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var index = 0; index < profile.Rules.Count; index++)
            {
                ValidateRule(profile.Rules[index], index, ruleIds, errors);
            }

            return new ProfileValidationResult(errors);
        }

        private static void ValidateRule(RuleDefinition? rule, int index, ISet<string> ruleIds, ICollection<string> errors)
        {
            var label = "Rule " + (index + 1);
            if (rule == null)
            {
                errors.Add(label + " is required.");
                return;
            }

            RequireText(rule.Id, label + " Id", errors);
            RequireText(rule.Name, label + " Name", errors);
            RequireText(rule.CategoryFilter, label + " CategoryFilter", errors);
            RequireText(rule.Message, label + " Message", errors);

            if (!string.IsNullOrWhiteSpace(rule.Id) && !ruleIds.Add(rule.Id.Trim()))
            {
                errors.Add("Duplicate rule id: " + rule.Id.Trim() + ".");
            }

            if (RequiresParameter(rule.Operator))
            {
                RequireText(rule.ParameterName, label + " ParameterName", errors);
            }

            switch (rule.Operator)
            {
                case RuleOperator.Equals:
                case RuleOperator.NotEquals:
                case RuleOperator.Contains:
                case RuleOperator.StartsWith:
                case RuleOperator.RegexMatch:
                    RequireText(rule.ExpectedValue, label + " ExpectedValue", errors);
                    break;
                case RuleOperator.InAllowedValues:
                    if (rule.AllowedValues == null || rule.AllowedValues.Count == 0 || rule.AllowedValues.All(string.IsNullOrWhiteSpace))
                    {
                        errors.Add(label + " AllowedValues must contain at least one value.");
                    }
                    break;
                case RuleOperator.NumericGreaterThan:
                case RuleOperator.NumericLessThan:
                    RequireText(rule.ExpectedValue, label + " ExpectedValue", errors);
                    if (!string.IsNullOrWhiteSpace(rule.ExpectedValue) &&
                        !double.TryParse(rule.ExpectedValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
                    {
                        errors.Add(label + " ExpectedValue must be numeric.");
                    }
                    break;
                case RuleOperator.NotEmpty:
                    break;
                default:
                    errors.Add(label + " Operator is not supported.");
                    break;
            }
        }

        private static bool RequiresParameter(RuleOperator ruleOperator)
        {
            return ruleOperator == RuleOperator.NotEmpty ||
                   ruleOperator == RuleOperator.Equals ||
                   ruleOperator == RuleOperator.NotEquals ||
                   ruleOperator == RuleOperator.Contains ||
                   ruleOperator == RuleOperator.StartsWith ||
                   ruleOperator == RuleOperator.RegexMatch ||
                   ruleOperator == RuleOperator.InAllowedValues ||
                   ruleOperator == RuleOperator.NumericGreaterThan ||
                   ruleOperator == RuleOperator.NumericLessThan;
        }

        private static void RequireText(string? value, string fieldName, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                errors.Add(fieldName + " is required.");
            }
        }
    }
}
