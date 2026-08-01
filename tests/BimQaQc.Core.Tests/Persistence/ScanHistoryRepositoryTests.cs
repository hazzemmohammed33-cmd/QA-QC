using System;
using System.IO;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;
using BimQaQc.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Persistence
{
    public sealed class ScanHistoryRepositoryTests : IDisposable
    {
        private readonly string _rootPath = Path.Combine(Path.GetTempPath(), "BimQaQcTests", Guid.NewGuid().ToString("N"));

        [Fact]
        public void Save_WritesScanResultUnderProjectDirectoryWithProjectTimestampFileName()
        {
            var repository = new ScanHistoryRepository(_rootPath);
            var scan = CreateScan("scan-1", new DateTime(2026, 7, 7, 8, 30, 0, DateTimeKind.Utc), 82);

            var path = repository.Save("project-guid", "Hospital Tower", scan);

            path.Should().StartWith(Path.Combine(_rootPath, "project-guid"));
            Path.GetFileName(path).Should().StartWith("Hospital_Tower_20260707-083000");
            Path.GetFileName(path).Should().EndWith(".json");
            File.Exists(path).Should().BeTrue();

            var loaded = repository.LoadAll("project-guid").Single();
            loaded.ScanId.Should().Be("scan-1");
            loaded.HealthScore.OverallScore.Should().Be(82);
        }

        [Fact]
        public void LoadLatest_ReturnsNewestScanByTimestamp()
        {
            var repository = new ScanHistoryRepository(_rootPath);
            repository.Save("project-guid", "Hospital Tower", CreateScan("old", new DateTime(2026, 7, 7, 8, 0, 0, DateTimeKind.Utc), 75));
            repository.Save("project-guid", "Hospital Tower", CreateScan("new", new DateTime(2026, 7, 7, 9, 0, 0, DateTimeKind.Utc), 88));

            var latest = repository.LoadLatest("project-guid");

            latest.Should().NotBeNull();
            latest!.ScanId.Should().Be("new");
        }

        [Fact]
        public void LoadLatest_WithProfileIdReturnsNewestScanForThatProfile()
        {
            var repository = new ScanHistoryRepository(_rootPath);
            repository.Save("project-guid", "Hospital Tower", CreateScan("general-old", new DateTime(2026, 7, 7, 8, 0, 0, DateTimeKind.Utc), 75, "general-model-qa"));
            repository.Save("project-guid", "Hospital Tower", CreateScan("coordination-newer", new DateTime(2026, 7, 7, 9, 0, 0, DateTimeKind.Utc), 66, "coordination-qa"));
            repository.Save("project-guid", "Hospital Tower", CreateScan("general-new", new DateTime(2026, 7, 7, 10, 0, 0, DateTimeKind.Utc), 88, "general-model-qa"));

            var latest = repository.LoadLatest("project-guid", "coordination-qa");

            latest.Should().NotBeNull();
            latest!.ScanId.Should().Be("coordination-newer");
        }

        public void Dispose()
        {
            if (Directory.Exists(_rootPath))
            {
                Directory.Delete(_rootPath, recursive: true);
            }
        }

        private static ScanResult CreateScan(string scanId, DateTime timestamp, int score, string profileId = "general-model-qa")
        {
            return new ScanResult
            {
                ScanId = scanId,
                TimestampUtc = timestamp,
                ProfileId = profileId,
                ProfileName = profileId == "coordination-qa" ? "Coordination QA" : "General Model QA",
                HealthScore = new ModelHealthScore { OverallScore = score },
                Issues =
                {
                    new QaIssue
                    {
                        Fingerprint = scanId + "-issue",
                        RuleId = "rule",
                        UniqueId = "uid",
                        ParameterName = "Mark"
                    }
                }
            };
        }
    }
}
