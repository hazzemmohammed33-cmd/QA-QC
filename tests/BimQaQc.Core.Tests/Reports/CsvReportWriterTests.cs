using System;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Reports;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Reports
{
    public sealed class CsvReportWriterTests
    {
        [Fact]
        public void Write_IncludesRequiredHeadersAndIssueRows()
        {
            var model = CreateReportModel();

            var csv = new CsvReportWriter().Write(model);

            csv.Should().StartWith("Severity,Title,Category,ElementId,UniqueId,Family,Type,Parameter,Status,Discipline,Message,FixSuggestion");
            csv.Should().Contain("Error");
            csv.Should().Contain("Door Fire Rating Required");
            csv.Should().Contain("204822");
            csv.Should().Contain("Architecture");
            csv.Should().Contain("Fill the Fire Rating value.");
        }

        [Fact]
        public void Write_EscapesSpecialCharacters()
        {
            var model = CreateReportModel();
            model.Issues[0].Message = "Missing value, confirm \"rated\" door\nbefore delivery.";

            var csv = new CsvReportWriter().Write(model);

            csv.Should().Contain("\"Missing value, confirm \"\"rated\"\" door\nbefore delivery.\"");
        }

        [Fact]
        public void FromScanResult_CalculatesSeverityCategoryAndRepeatedRuleSummaries()
        {
            var model = CreateReportModel();

            model.SeveritySummary.Single(item => item.Severity == "Error").Count.Should().Be(1);
            model.CategorySummary.Single(item => item.Category == "Doors").IssueCount.Should().Be(2);
            model.TopRepeatedRules.First().RuleId.Should().Be("door-fire-rating");
            model.TopRepeatedRules.First().Count.Should().Be(2);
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
                    },
                    new QaIssue
                    {
                        RuleId = "door-fire-rating",
                        Severity = IssueSeverity.Warning,
                        Status = IssueStatus.Open,
                        ElementId = 204823,
                        UniqueId = "uid-door-2",
                        Category = "Doors",
                        Family = "Single-Flush",
                        Type = "30 x 84",
                        ParameterName = "Fire Rating",
                        Title = "Door Fire Rating Review",
                        Message = "Fire Rating should be reviewed.",
                        FixSuggestion = "Confirm door rating.",
                        AssignedDiscipline = IssueDiscipline.Architecture
                    }
                }
            };

            return ReportModel.FromScanResult(result, "Hospital Tower", "Revit_Model_v24.rvt", "2024");
        }
    }
}
