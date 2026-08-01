using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Core.Rules
{
    public sealed class RuleEngine
    {
        public ScanResult Evaluate(QaProfile profile, IReadOnlyList<ElementSnapshot> snapshots)
        {
            var stopwatch = Stopwatch.StartNew();
            var safeSnapshots = snapshots ?? Array.Empty<ElementSnapshot>();
            var issues = new List<QaIssue>();

            if (profile?.Rules != null)
            {
                foreach (var snapshot in safeSnapshots)
                {
                    if (snapshot == null)
                    {
                        continue;
                    }

                    foreach (var definition in profile.Rules.Where(rule => rule.IsEnabled && CategoryMatches(rule, snapshot)))
                    {
                        var strategy = RuleFactory.Create(definition.Operator);
                        issues.AddRange(strategy.Evaluate(snapshot, definition));
                    }
                }
            }

            stopwatch.Stop();

            return new ScanResult
            {
                ProfileId = profile?.Id ?? string.Empty,
                ProfileName = profile?.Name ?? string.Empty,
                Scope = ScanScope.WholeModel,
                ElementCount = safeSnapshots.Count,
                Duration = stopwatch.Elapsed,
                Issues = issues
            };
        }

        private static bool CategoryMatches(RuleDefinition definition, ElementSnapshot snapshot)
        {
            if (string.IsNullOrWhiteSpace(definition.CategoryFilter))
            {
                return true;
            }

            if (string.Equals(definition.CategoryFilter, "Model Elements", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(definition.CategoryFilter, "All", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return string.Equals(definition.CategoryFilter.Trim(), snapshot.Category?.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }
}
