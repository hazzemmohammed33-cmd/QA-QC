using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    internal static class RuleValue
    {
        public static string? Get(ElementSnapshot snapshot, RuleDefinition definition)
        {
            return snapshot?.GetParameter(definition.ParameterName);
        }

        public static bool IsMissing(string? value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        public static string Normalize(string? value)
        {
            return (value ?? string.Empty).Trim();
        }
    }
}
