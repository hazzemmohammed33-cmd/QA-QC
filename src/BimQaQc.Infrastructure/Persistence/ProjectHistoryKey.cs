using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BimQaQc.Infrastructure.Persistence
{
    public static class ProjectHistoryKey
    {
        public static string Create(
            string? filePath,
            string? projectInformationUniqueId,
            string? projectName,
            string? modelFileName,
            string? runtimeDocumentId)
        {
            var normalizedPath = NormalizePath(filePath);
            if (!string.IsNullOrWhiteSpace(normalizedPath))
            {
                return "file-" + Hash(normalizedPath).Substring(0, 32);
            }

            var runtime = Normalize(runtimeDocumentId);
            if (!string.IsNullOrWhiteSpace(runtime))
            {
                return "unsaved-" + Hash(JoinParts(projectInformationUniqueId, projectName, modelFileName, runtime)).Substring(0, 32);
            }

            return "legacy-" + Hash(JoinParts(projectInformationUniqueId, projectName, modelFileName, "local-project")).Substring(0, 32);
        }

        private static string NormalizePath(string? filePath)
        {
            var safePath = filePath ?? string.Empty;
            if (string.IsNullOrWhiteSpace(safePath))
            {
                return string.Empty;
            }

            try
            {
                return Path.GetFullPath(safePath.Trim())
                    .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    .ToUpperInvariant();
            }
            catch (Exception)
            {
                return safePath.Trim().ToUpperInvariant();
            }
        }

        private static string JoinParts(params string?[] parts)
        {
            return string.Join("|", parts.Select(Normalize));
        }

        private static string Normalize(string? value)
        {
            var safeValue = value ?? string.Empty;
            return string.IsNullOrWhiteSpace(safeValue)
                ? string.Empty
                : safeValue.Trim().ToUpperInvariant();
        }

        private static string Hash(string value)
        {
            var sha = SHA256.Create();
            if (sha == null)
            {
                throw new InvalidOperationException("SHA256 provider is not available.");
            }

            using (sha)
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty));
                var builder = new StringBuilder(bytes.Length * 2);
                foreach (var item in bytes)
                {
                    builder.Append(item.ToString("x2"));
                }

                return builder.ToString();
            }
        }
    }
}
