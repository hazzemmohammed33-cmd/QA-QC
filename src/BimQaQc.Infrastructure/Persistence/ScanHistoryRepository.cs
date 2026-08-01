using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using BimQaQc.Core.Scanning;

namespace BimQaQc.Infrastructure.Persistence
{
    public sealed class ScanHistoryRepository
    {
        private readonly string _rootPath;
        private readonly JsonFileStore _store;

        public ScanHistoryRepository(string? rootPath = null, JsonFileStore? store = null)
        {
            _rootPath = string.IsNullOrWhiteSpace(rootPath)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimQaQc", "History")
                : rootPath!;
            _store = store ?? new JsonFileStore();
        }

        public string Save(string projectGuid, string projectName, ScanResult scanResult)
        {
            if (scanResult == null)
            {
                throw new ArgumentNullException(nameof(scanResult));
            }

            var projectDirectory = GetProjectDirectory(projectGuid);
            Directory.CreateDirectory(projectDirectory);

            var timestamp = scanResult.TimestampUtc == default
                ? DateTime.UtcNow
                : scanResult.TimestampUtc.ToUniversalTime();
            var baseFileName = Sanitize(projectName) + "_" + timestamp.ToString("yyyyMMdd-HHmmss");
            var path = EnsureUniquePath(Path.Combine(projectDirectory, baseFileName + ".json"));

            _store.Write(path, scanResult);
            return path;
        }

        public IReadOnlyList<ScanResult> LoadAll(string projectGuid)
        {
            var directory = GetProjectDirectory(projectGuid);
            if (!Directory.Exists(directory))
            {
                return Array.Empty<ScanResult>();
            }

            return Directory
                .GetFiles(directory, "*.json")
                .Where(path => !string.Equals(Path.GetFileName(path), IssueStatusRepository.FileName, StringComparison.OrdinalIgnoreCase))
                .Select(path => _store.Read<ScanResult>(path))
                .Where(scan => scan != null)
                .Select(scan => scan!)
                .OrderBy(scan => scan.TimestampUtc)
                .ToList();
        }

        public ScanResult? LoadLatest(string projectGuid)
        {
            return LoadAll(projectGuid)
                .OrderByDescending(scan => scan.TimestampUtc)
                .FirstOrDefault();
        }

        public ScanResult? LoadLatest(string projectGuid, string? profileId)
        {
            var scans = LoadAll(projectGuid);
            if (!string.IsNullOrWhiteSpace(profileId))
            {
                scans = scans
                    .Where(scan => string.Equals(scan.ProfileId, profileId, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return scans
                .OrderByDescending(scan => scan.TimestampUtc)
                .FirstOrDefault();
        }

        public string GetProjectDirectory(string projectGuid)
        {
            return Path.Combine(_rootPath, SanitizeProjectGuid(projectGuid));
        }

        private static string EnsureUniquePath(string path)
        {
            if (!File.Exists(path))
            {
                return path;
            }

            var directory = Path.GetDirectoryName(path) ?? string.Empty;
            var fileName = Path.GetFileNameWithoutExtension(path);
            var extension = Path.GetExtension(path);

            for (var index = 2; index < 1000; index++)
            {
                var candidate = Path.Combine(directory, fileName + "-" + index + extension);
                if (!File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return Path.Combine(directory, fileName + "-" + Guid.NewGuid().ToString("N") + extension);
        }

        private static string SanitizeProjectGuid(string projectGuid)
        {
            if (string.IsNullOrWhiteSpace(projectGuid))
            {
                return "local-project";
            }

            var value = projectGuid.Trim();
            var builder = new StringBuilder(value.Length);
            foreach (var character in value)
            {
                builder.Append(char.IsLetterOrDigit(character) || character == '-' ? character : '_');
            }

            return Regex.Replace(builder.ToString(), "_+", "_").Trim('_');
        }

        private static string Sanitize(string value)
        {
            var normalized = string.IsNullOrWhiteSpace(value) ? "Untitled_Project" : value.Trim();
            var builder = new StringBuilder(normalized.Length);
            foreach (var character in normalized)
            {
                builder.Append(char.IsLetterOrDigit(character) ? character : '_');
            }

            return Regex.Replace(builder.ToString(), "_+", "_").Trim('_');
        }
    }
}
