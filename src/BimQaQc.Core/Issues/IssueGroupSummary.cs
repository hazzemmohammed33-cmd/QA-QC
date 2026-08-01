using System.Collections.Generic;
using System.Globalization;

namespace BimQaQc.Core.Issues
{
    public sealed class IssueGroupSummary
    {
        public string Key { get; set; } = string.Empty;

        public string RuleId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public IssueSeverity Severity { get; set; }

        public string Category { get; set; } = string.Empty;

        public string ParameterName { get; set; } = string.Empty;

        public IssueStatus Status { get; set; }

        public IssueDiscipline Discipline { get; set; }

        public int Count { get; set; }

        public List<long> SampleElementIds { get; set; } = new List<long>();

        public string SummaryText => Count.ToString(CultureInfo.InvariantCulture) +
                                     " elements - " +
                                     Title +
                                     " (" +
                                     Severity +
                                     ")";

        public string CountText => Count.ToString(CultureInfo.InvariantCulture) +
                                   (Count == 1 ? " element" : " elements");

        public string DetailText => "Category: " +
                                    Normalize(Category) +
                                    " | Parameter: " +
                                    Normalize(ParameterName) +
                                    " | Status: " +
                                    Status +
                                    " | Discipline: " +
                                    Discipline;

        private static string Normalize(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "-" : value;
        }
    }
}
