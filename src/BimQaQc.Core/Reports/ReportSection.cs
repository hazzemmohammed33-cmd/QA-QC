using System.Collections.Generic;

namespace BimQaQc.Core.Reports
{
    public sealed class ReportSection
    {
        public string Title { get; set; } = string.Empty;

        public List<ReportMetadataPair> MetadataPairs { get; set; } = new List<ReportMetadataPair>();

        public List<string> TableHeaders { get; set; } = new List<string>();

        public List<ReportTableRow> TableRows { get; set; } = new List<ReportTableRow>();
    }

    public sealed class ReportMetadataPair
    {
        public string Label { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;
    }

    public sealed class ReportTableRow
    {
        public List<string> Cells { get; set; } = new List<string>();
    }
}
