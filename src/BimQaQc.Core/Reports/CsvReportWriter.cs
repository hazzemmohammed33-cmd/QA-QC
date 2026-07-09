using System;
using System.Globalization;
using System.IO;
using System.Text;
using CsvHelper;

namespace BimQaQc.Core.Reports
{
    public sealed class CsvReportWriter
    {
        private static readonly string[] Headers =
        {
            "Severity",
            "Title",
            "Category",
            "ElementId",
            "UniqueId",
            "Family",
            "Type",
            "Parameter",
            "Status",
            "Discipline",
            "Message",
            "FixSuggestion"
        };

        public string Write(ReportModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                foreach (var header in Headers)
                {
                    csv.WriteField(header);
                }

                csv.NextRecord();

                foreach (var issue in model.Issues)
                {
                    csv.WriteField(issue.Severity.ToString());
                    csv.WriteField(issue.Title ?? string.Empty);
                    csv.WriteField(issue.Category ?? string.Empty);
                    csv.WriteField(issue.ElementId);
                    csv.WriteField(issue.UniqueId ?? string.Empty);
                    csv.WriteField(issue.Family ?? string.Empty);
                    csv.WriteField(issue.Type ?? string.Empty);
                    csv.WriteField(issue.ParameterName ?? string.Empty);
                    csv.WriteField(issue.Status.ToString());
                    csv.WriteField(issue.AssignedDiscipline.ToString());
                    csv.WriteField(issue.Message ?? string.Empty);
                    csv.WriteField(issue.FixSuggestion ?? string.Empty);
                    csv.NextRecord();
                }

                return writer.ToString();
            }
        }

        public void WriteToFile(ReportModel model, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Report path is required.", nameof(path));
            }

            File.WriteAllText(path, Write(model), new UTF8Encoding(false));
        }
    }
}
