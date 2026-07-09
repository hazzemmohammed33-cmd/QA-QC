using System;
using System.Collections.Generic;
using System.IO;
using BimQaQc.Core.Issues;
using BimQaQc.Infrastructure.Persistence;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Persistence
{
    public sealed class IssueStatePersistenceServiceTests : IDisposable
    {
        private readonly string _rootPath = Path.Combine(Path.GetTempPath(), "BimQaQcTests", Guid.NewGuid().ToString("N"));

        [Fact]
        public void ApplySavedState_UpdatesIssueStatusAndNoteByFingerprint()
        {
            var repository = new IssueStatusRepository(_rootPath);
            repository.Save("project-guid", "fingerprint-1", IssueStatus.InProgress, "Coordinate with the BIM lead.");
            var service = new IssueStatePersistenceService(repository);
            var issues = new List<QaIssue>
            {
                new QaIssue
                {
                    Fingerprint = "fingerprint-1",
                    Status = IssueStatus.Open,
                    Note = string.Empty
                }
            };

            service.ApplySavedState("project-guid", issues);

            issues[0].Status.Should().Be(IssueStatus.InProgress);
            issues[0].Note.Should().Be("Coordinate with the BIM lead.");
            issues[0].UpdatedAtUtc.Should().NotBeNull();
        }

        [Fact]
        public void SaveIssueState_StoresStatusAndNoteForLaterScans()
        {
            var repository = new IssueStatusRepository(_rootPath);
            var service = new IssueStatePersistenceService(repository);
            var issue = new QaIssue
            {
                Fingerprint = "fingerprint-2",
                Status = IssueStatus.Resolved,
                Note = "Reviewed and accepted."
            };

            service.SaveIssueState("project-guid", issue);

            var record = repository.Get("project-guid", "fingerprint-2");
            record.Should().NotBeNull();
            record!.Status.Should().Be(IssueStatus.Resolved);
            record.Note.Should().Be("Reviewed and accepted.");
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
