using System;
using System.Collections.Generic;
using System.Linq;

namespace BimQaQc.Core.Scanning
{
    public sealed class ElementSnapshot
    {
        public long ElementId { get; set; }

        public string UniqueId { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string FamilyName { get; set; } = string.Empty;

        public string TypeName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? LevelName { get; set; }

        public string? WorksetName { get; set; }

        public IDictionary<string, string?> Parameters { get; set; } = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        public string? GetParameter(string parameterName)
        {
            if (string.IsNullOrWhiteSpace(parameterName) || Parameters == null)
            {
                return null;
            }

            if (Parameters.TryGetValue(parameterName, out var value))
            {
                return value;
            }

            var match = Parameters.FirstOrDefault(pair => string.Equals(pair.Key, parameterName, StringComparison.OrdinalIgnoreCase));
            return string.IsNullOrEmpty(match.Key) ? null : match.Value;
        }
    }
}
