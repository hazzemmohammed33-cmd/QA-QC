using System;
using System.IO;
using System.Linq;
using BimQaQc.Core.Issues;
using BimQaQc.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Persistence
{
    public sealed class IssueStatusRepositoryTests : IDisposable
    {
        private readonly string _rootPath = Path.Combine(Path.GetTempPath(), "BimQaQcTests", Guid.NewGuid().ToString("N"));

        [Fact]
        public void SaveAndGet_StoresIssueStatusAndNoteByFingerprint()
        {
            var repository = new IssueStatusRepository(_rootPath);

            repository.Save("project-guid", "fingerprint-1", IssueStatus.InProgress, "Needs BIM lead review.");

            var record = repository.Get("project-guid", "fingerprint-1");
            record.Should().NotBeNull();
            record!.Fingerprint.Should().Be("fingerprint-1");
            record.Status.Should().Be(IssueStatus.InProgress);
            record.Note.Should().Be("Needs BIM lead review.");
        }

        [Fact]
        public void Save_UpdatesExistingFingerprintWithoutDuplicatingRecords()
        {
            var repository = new IssueStatusRepository(_rootPath);

            repository.Save("project-guid", "fingerprint-1", IssueStatus.Open, "Initial note");
            repository.Save("project-guid", "fingerprint-1", IssueStatus.Resolved, "Fixed");

            var records = repository.LoadAll("project-guid");
            records.Should().ContainSingle();
            records.Single().Status.Should().Be(IssueStatus.Resolved);
            records.Single().Note.Should().Be("Fixed");
        }

        public void Dispose()
        {
            if (Directory.Exists(_rootPath))
            {
                Directory.Delete(_rootPath, recursive: true);
            }
        }
    }
}
