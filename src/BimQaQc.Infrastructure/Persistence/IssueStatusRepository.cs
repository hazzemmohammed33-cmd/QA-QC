using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BimQaQc.Core.Issues;

namespace BimQaQc.Infrastructure.Persistence
{
    public sealed class IssueStatusRepository
    {
        internal const string FileName = "issue-status.json";

        private readonly string _rootPath;
        private readonly JsonFileStore _store;

        public IssueStatusRepository(string? rootPath = null, JsonFileStore? store = null)
        {
            _rootPath = string.IsNullOrWhiteSpace(rootPath)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimQaQc", "History")
                : rootPath!;
            _store = store ?? new JsonFileStore();
        }

        public void Save(string projectGuid, string fingerprint, IssueStatus status, string? note)
        {
            if (string.IsNullOrWhiteSpace(fingerprint))
            {
                throw new ArgumentException("Issue fingerprint is required.", nameof(fingerprint));
            }

            var records = LoadAll(projectGuid).ToList();
            var existing = records.FirstOrDefault(record =>
                string.Equals(record.Fingerprint, fingerprint, StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                records.Add(new IssueStatusRecord
                {
                    Fingerprint = fingerprint.Trim(),
                    Status = status,
                    Note = note ?? string.Empty,
                    UpdatedAtUtc = DateTime.UtcNow
                });
            }
            else
            {
                existing.Status = status;
                existing.Note = note ?? string.Empty;
                existing.UpdatedAtUtc = DateTime.UtcNow;
            }

            _store.Write(GetStatusPath(projectGuid), records.OrderBy(record => record.Fingerprint).ToList());
        }

        public IssueStatusRecord? Get(string projectGuid, string fingerprint)
        {
            if (string.IsNullOrWhiteSpace(fingerprint))
            {
                return null;
            }

            return LoadAll(projectGuid).FirstOrDefault(record =>
                string.Equals(record.Fingerprint, fingerprint, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<IssueStatusRecord> LoadAll(string projectGuid)
        {
            return _store.Read<List<IssueStatusRecord>>(GetStatusPath(projectGuid)) ?? new List<IssueStatusRecord>();
        }

        private string GetStatusPath(string projectGuid)
        {
            return Path.Combine(_rootPath, SanitizeProjectGuid(projectGuid), FileName);
        }

        private static string SanitizeProjectGuid(string projectGuid)
        {
            if (string.IsNullOrWhiteSpace(projectGuid))
            {
                return "local-project";
            }

            var chars = projectGuid.Trim().Select(character => char.IsLetterOrDigit(character) || character == '-' ? character : '_').ToArray();
            return new string(chars);
        }
    }

    public sealed class IssueStatusRecord
    {
        public string Fingerprint { get; set; } = string.Empty;

        public IssueStatus Status { get; set; } = IssueStatus.Open;

        public string Note { get; set; } = string.Empty;

        public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
