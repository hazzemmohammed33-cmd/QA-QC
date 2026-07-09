using System;
using System.IO;

namespace BimQaQc.Infrastructure.Settings
{
    public sealed class AppSettings
    {
        public string ProfileDirectory { get; set; } = string.Empty;

        public string HistoryDirectory { get; set; } = string.Empty;

        public string ReportDirectory { get; set; } = string.Empty;

        public string DefaultProfileId { get; set; } = "general-model-qa";

        public bool OpenHtmlReportsAfterExport { get; set; } = true;

        public bool AutoSaveIssueState { get; set; } = true;

        public static AppSettings CreateDefault()
        {
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "BimQaQc");

            return new AppSettings
            {
                ProfileDirectory = Path.Combine(root, "Profiles"),
                HistoryDirectory = Path.Combine(root, "History"),
                ReportDirectory = Path.Combine(root, "Reports"),
                DefaultProfileId = "general-model-qa",
                OpenHtmlReportsAfterExport = true,
                AutoSaveIssueState = true
            };
        }

        public void Normalize()
        {
            var defaults = CreateDefault();

            if (string.IsNullOrWhiteSpace(ProfileDirectory))
            {
                ProfileDirectory = defaults.ProfileDirectory;
            }

            if (string.IsNullOrWhiteSpace(HistoryDirectory))
            {
                HistoryDirectory = defaults.HistoryDirectory;
            }

            if (string.IsNullOrWhiteSpace(ReportDirectory))
            {
                ReportDirectory = defaults.ReportDirectory;
            }

            if (string.IsNullOrWhiteSpace(DefaultProfileId))
            {
                DefaultProfileId = defaults.DefaultProfileId;
            }
        }
    }
}
