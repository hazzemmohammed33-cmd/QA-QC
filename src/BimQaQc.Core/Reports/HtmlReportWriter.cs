using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

namespace BimQaQc.Core.Reports
{
    public sealed class HtmlReportWriter
    {
        public string Write(ReportModel model)
        {
            if (model == null)
            {
                throw new ArgumentNullException(nameof(model));
            }

            var html = new StringBuilder();
            html.AppendLine("<!doctype html>");
            html.AppendLine("<html lang=\"en\">");
            html.AppendLine("<head>");
            html.AppendLine("  <meta charset=\"utf-8\">");
            html.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
            html.AppendLine("  <title>BIM QA/QC Report</title>");
            html.AppendLine("  <style>");
            html.AppendLine("    :root{--primary:#0696D7;--primary-container:#007CB3;--surface:#F6FAFF;--on-surface:#171C20;--variant:#3F4850;--outline:#6F7881;--outline-variant:#BEC8D1;--container:#EAEEF4;--error:#BA1A1A;--warning:#AD6200;}");
            html.AppendLine("    *{box-sizing:border-box} body{margin:0;background:var(--surface);color:var(--on-surface);font-family:Inter,Segoe UI,Arial,sans-serif;font-size:13px;line-height:1.38}");
            html.AppendLine("    header{background:#fff;border-bottom:1px solid var(--outline-variant);padding:18px 24px} h1{font-size:20px;margin:0 0 4px;font-weight:650} h2{font-size:14px;margin:0 0 12px;font-weight:650}");
            html.AppendLine("    main{padding:18px 24px}.grid{display:grid;gap:12px}.meta{grid-template-columns:repeat(4,minmax(0,1fr))}.scores{grid-template-columns:repeat(5,minmax(0,1fr))}.severity{grid-template-columns:repeat(3,minmax(0,1fr))}");
            html.AppendLine("    .card{background:#fff;border:1px solid var(--outline-variant);border-radius:4px;padding:14px}.label{font-size:10px;font-weight:700;color:var(--variant);text-transform:uppercase;letter-spacing:.05em}.value{font-size:22px;font-weight:650;margin-top:4px}.score{color:var(--primary)}");
            html.AppendLine("    table{width:100%;border-collapse:collapse;background:#fff;border:1px solid var(--outline-variant);border-radius:4px;overflow:hidden} th{font-size:10px;text-transform:uppercase;color:var(--outline);text-align:left;background:#fff;padding:7px;border-bottom:1px solid var(--outline-variant)} td{font-size:11px;padding:7px;border-bottom:1px solid var(--outline-variant);vertical-align:top} tr:nth-child(even){background:#F9FAFB}");
            html.AppendLine("    .badge{display:inline-block;padding:2px 6px;border-radius:3px;font-size:10px;font-weight:700}.error{background:#FCEEEE;color:var(--error)}.warning{background:#FFF4E5;color:var(--warning)}.info{background:#EAF6FC;color:var(--primary)} footer{padding:12px 24px;color:var(--outline);font-size:11px}");
            html.AppendLine("  </style>");
            html.AppendLine("</head>");
            html.AppendLine("<body>");
            AppendHeader(html, model);
            html.AppendLine("  <main>");
            AppendMetadata(html, model);
            AppendScores(html, model);
            AppendSeverity(html, model);
            AppendCategorySummary(html, model);
            AppendIssueTable(html, model);
            html.AppendLine("  </main>");
            html.Append("  <footer>Generated ");
            html.Append(Encode(DateTime.UtcNow.ToString("u", CultureInfo.InvariantCulture)));
            html.AppendLine("</footer>");
            html.AppendLine("</body>");
            html.AppendLine("</html>");
            return html.ToString();
        }

        public void WriteToFile(ReportModel model, string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Report path is required.", nameof(path));
            }

            File.WriteAllText(path, Write(model), new UTF8Encoding(false));
        }

        private static void AppendHeader(StringBuilder html, ReportModel model)
        {
            html.AppendLine("  <header>");
            html.AppendLine("    <h1>BIM QA/QC Report</h1>");
            html.Append("    <div>");
            html.Append(Encode(model.ProjectName));
            html.Append(" · ");
            html.Append(Encode(model.FileName));
            html.Append(" · Revit ");
            html.Append(Encode(model.RevitVersion));
            html.AppendLine("</div>");
            html.AppendLine("  </header>");
        }

        private static void AppendMetadata(StringBuilder html, ReportModel model)
        {
            html.AppendLine("    <section class=\"grid meta\">");
            AppendMetadataCard(html, "Profile", string.IsNullOrWhiteSpace(model.ProfileName) ? model.ProfileId : model.ProfileName);
            AppendMetadataCard(html, "Scope", model.Scope.ToString());
            AppendMetadataCard(html, "Elements Scanned", model.ElementCount.ToString(CultureInfo.InvariantCulture));
            AppendMetadataCard(html, "Scan Time", model.ScanTimestampUtc.ToString("u", CultureInfo.InvariantCulture));
            html.AppendLine("    </section>");
        }

        private static void AppendScores(StringBuilder html, ReportModel model)
        {
            html.AppendLine("    <section class=\"card\" style=\"margin-top:12px\">");
            html.AppendLine("      <h2>Model Health</h2>");
            html.AppendLine("      <div class=\"grid scores\">");
            AppendScoreCard(html, "Overall", model.HealthScore.OverallScore);
            AppendScoreCard(html, "Data Completeness", model.HealthScore.DataCompleteness);
            AppendScoreCard(html, "Naming Compliance", model.HealthScore.NamingCompliance);
            AppendScoreCard(html, "Documentation Readiness", model.HealthScore.DocumentationReadiness);
            AppendScoreCard(html, "Delivery Readiness", model.HealthScore.DeliveryReadiness);
            html.AppendLine("      </div>");
            html.AppendLine("    </section>");
        }

        private static void AppendSeverity(StringBuilder html, ReportModel model)
        {
            html.AppendLine("    <section class=\"card\" style=\"margin-top:12px\">");
            html.AppendLine("      <h2>Severity Summary</h2>");
            html.AppendLine("      <div class=\"grid severity\">");
            foreach (var item in model.SeveritySummary)
            {
                html.Append("        <div><span class=\"badge ");
                html.Append(Encode(item.Severity.ToLowerInvariant()));
                html.Append("\">");
                html.Append(Encode(item.Severity));
                html.Append("</span><div class=\"value\">");
                html.Append(item.Count.ToString(CultureInfo.InvariantCulture));
                html.AppendLine("</div></div>");
            }

            html.AppendLine("      </div>");
            html.AppendLine("    </section>");
        }

        private static void AppendCategorySummary(StringBuilder html, ReportModel model)
        {
            html.AppendLine("    <section style=\"margin-top:12px\">");
            html.AppendLine("      <h2>Category Summary</h2>");
            html.AppendLine("      <table><thead><tr><th>Category</th><th>Issues</th><th>Errors</th><th>Warnings</th><th>Info</th><th>Score</th></tr></thead><tbody>");
            foreach (var item in model.CategorySummary)
            {
                html.Append("        <tr><td>");
                html.Append(Encode(item.Category));
                html.Append("</td><td>");
                html.Append(item.IssueCount.ToString(CultureInfo.InvariantCulture));
                html.Append("</td><td>");
                html.Append(item.ErrorCount.ToString(CultureInfo.InvariantCulture));
                html.Append("</td><td>");
                html.Append(item.WarningCount.ToString(CultureInfo.InvariantCulture));
                html.Append("</td><td>");
                html.Append(item.InfoCount.ToString(CultureInfo.InvariantCulture));
                html.Append("</td><td>");
                html.Append(item.Score.ToString(CultureInfo.InvariantCulture));
                html.AppendLine("</td></tr>");
            }

            html.AppendLine("      </tbody></table>");
            html.AppendLine("    </section>");
        }

        private static void AppendIssueTable(StringBuilder html, ReportModel model)
        {
            html.AppendLine("    <section style=\"margin-top:12px\">");
            html.AppendLine("      <h2>Issue List</h2>");
            html.AppendLine("      <table><thead><tr><th>Severity</th><th>Title</th><th>Category</th><th>ElementId</th><th>UniqueId</th><th>Family</th><th>Type</th><th>Parameter</th><th>Status</th><th>Discipline</th><th>Message</th><th>FixSuggestion</th></tr></thead><tbody>");
            foreach (var issue in model.Issues)
            {
                html.Append("        <tr><td><span class=\"badge ");
                html.Append(Encode(issue.Severity.ToString().ToLowerInvariant()));
                html.Append("\">");
                html.Append(Encode(issue.Severity.ToString()));
                html.Append("</span></td><td>");
                html.Append(Encode(issue.Title));
                html.Append("</td><td>");
                html.Append(Encode(issue.Category));
                html.Append("</td><td>");
                html.Append(issue.ElementId.ToString(CultureInfo.InvariantCulture));
                html.Append("</td><td>");
                html.Append(Encode(issue.UniqueId));
                html.Append("</td><td>");
                html.Append(Encode(issue.Family));
                html.Append("</td><td>");
                html.Append(Encode(issue.Type));
                html.Append("</td><td>");
                html.Append(Encode(issue.ParameterName));
                html.Append("</td><td>");
                html.Append(Encode(issue.Status.ToString()));
                html.Append("</td><td>");
                html.Append(Encode(issue.AssignedDiscipline.ToString()));
                html.Append("</td><td>");
                html.Append(Encode(issue.Message));
                html.Append("</td><td>");
                html.Append(Encode(issue.FixSuggestion));
                html.AppendLine("</td></tr>");
            }

            html.AppendLine("      </tbody></table>");
            html.AppendLine("    </section>");
        }

        private static void AppendMetadataCard(StringBuilder html, string label, string value)
        {
            html.Append("      <div class=\"card\"><div class=\"label\">");
            html.Append(Encode(label));
            html.Append("</div><div>");
            html.Append(Encode(value));
            html.AppendLine("</div></div>");
        }

        private static void AppendScoreCard(StringBuilder html, string label, int value)
        {
            html.Append("        <div><div class=\"label\">");
            html.Append(Encode(label));
            html.Append("</div><div class=\"value score\">");
            html.Append(value.ToString(CultureInfo.InvariantCulture));
            html.AppendLine("</div></div>");
        }

        private static string Encode(string? value)
        {
            return WebUtility.HtmlEncode(value ?? string.Empty);
        }
    }
}
