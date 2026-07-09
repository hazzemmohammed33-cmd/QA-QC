using System;
using System.Collections.Generic;
using System.Linq;
using BimQaQc.Core.Issues;

namespace BimQaQc.Infrastructure.Persistence
{
    public sealed class IssueStatePersistenceService
    {
        private readonly IssueStatusRepository _repository;

        public IssueStatePersistenceService(IssueStatusRepository? repository = null)
        {
            _repository = repository ?? new IssueStatusRepository();
        }

        public void ApplySavedState(string projectGuid, IEnumerable<QaIssue> issues)
        {
            if (issues == null)
            {
                return;
            }

            var records = _repository
                .LoadAll(projectGuid)
                .Where(record => !string.IsNullOrWhiteSpace(record.Fingerprint))
                .ToDictionary(record => record.Fingerprint, StringComparer.OrdinalIgnoreCase);

            foreach (var issue in issues.Where(issue => !string.IsNullOrWhiteSpace(issue.Fingerprint)))
            {
                if (!records.TryGetValue(issue.Fingerprint, out var record))
                {
                    continue;
                }

                issue.Status = record.Status;
                issue.Note = record.Note ?? string.Empty;
                issue.UpdatedAtUtc = record.UpdatedAtUtc;
            }
        }

        public void SaveIssueState(string projectGuid, QaIssue issue)
        {
            if (issue == null)
            {
                throw new ArgumentNullException(nameof(issue));
            }

            SaveIssueState(projectGuid, issue.Fingerprint, issue.Status, issue.Note);
        }

        public void SaveIssueState(string projectGuid, string fingerprint, IssueStatus status, string? note)
        {
            _repository.Save(projectGuid, fingerprint, status, note);
        }
    }
}
