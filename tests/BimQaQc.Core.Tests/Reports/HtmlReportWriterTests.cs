using System;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Reports;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Reports
{
    public sealed class HtmlReportWriterTests
    {
        [Fact]
        public void Write_GeneratesSelfContainedHtmlWithDesignTokensAndSections()
        {
            var html = new HtmlReportWriter().Write(CreateReportModel());

            html.Should().Contain("<!doctype html>");
            html.Should().Contain("BIM QA/QC Report");
            html.Should().Contain("Hospital Tower");
            html.Should().Contain("#0696D7");
            html.Should().Contain("Model Health");
            html.Should().Contain("Severity Summary");
            html.Should().Contain("Category Summary");
            html.Should().Contain("Issue List");
            html.Should().Contain("Generated");
        }

        [Fact]
        public void Write_RendersScoresAndIssueTableContent()
        {
            var html = new HtmlReportWriter().Write(CreateReportModel());

            html.Should().Contain("82");
            html.Should().Contain("Data Completeness");
            html.Should().Contain("Door Fire Rating Required");
            html.Should().Contain("204822");
            html.Should().Contain("Fire Rating");
            html.Should().Contain("Fill the Fire Rating value.");
        }

        [Fact]
        public void Write_HtmlEncodesIssueContent()
        {
            var model = CreateReportModel();
            model.Issues[0].Title = "<script>alert('x')</script>";

            var html = new HtmlReportWriter().Write(model);

            html.Should().Contain("&lt;script&gt;alert(&#39;x&#39;)&lt;/script&gt;");
            html.Should().NotContain("<script>alert");
        }

        private static ReportModel CreateReportModel()
        {
            var result = new ScanResult
            {
                ScanId = "scan-1",
                TimestampUtc = new DateTime(2026, 7, 7, 8, 30, 0, DateTimeKind.Utc),
                ProfileId = "general-model-qa",
                ProfileName = "General Model QA",
                Scope = ScanScope.WholeModel,
                ElementCount = 12,
                HealthScore = new ModelHealthScore
                {
                    OverallScore = 82,
                    DataCompleteness = 75,
                    NamingCompliance = 96,
                    DocumentationReadiness = 88,
                    DeliveryReadiness = 91
                },
                Issues =
                {
                    new QaIssue
                    {
                        RuleId = "door-fire-rating",
                        Severity = IssueSeverity.Error,
                        Status = IssueStatus.Open,
                        ElementId = 204822,
                        UniqueId = "uid-door-1",
                        Category = "Doors",
                        Family = "Single-Flush",
                        Type = "36 x 84",
                        ParameterName = "Fire Rating",
                        Title = "Door Fire Rating Required",
                        Message = "Fire Rating is empty.",
                        FixSuggestion = "Fill the Fire Rating value.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    }
                }
            };

            return ReportModel.FromScanResult(result, "Hospital Tower", "Revit_Model_v24.rvt", "2024");
        }
    }
}
