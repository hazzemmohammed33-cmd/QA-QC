using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace BimQaQc.Core.Issues
{
    public static class IssueFingerprint
    {
        public static string Create(string ruleId, string elementUniqueId, string parameterName)
        {
            var input = Normalize(ruleId) + "|" + Normalize(elementUniqueId) + "|" + Normalize(parameterName);

            using (var sha = SHA256.Create())
            {
                var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var builder = new StringBuilder(bytes.Length * 2);

                foreach (var value in bytes)
                {
                    builder.Append(value.ToString("x2", CultureInfo.InvariantCulture));
                }

                return builder.ToString();
            }
        }

        private static string Normalize(string? value)
        {
            return (value ?? string.Empty).Trim().ToLowerInvariant();
        }
    }
}
