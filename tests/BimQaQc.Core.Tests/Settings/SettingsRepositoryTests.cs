using System;
using System.IO;
using BimQaQc.Infrastructure.Settings;
using FluentAssertions;
using Xunit;

namespace BimQaQc.Core.Tests.Settings
{
    public sealed class SettingsRepositoryTests : IDisposable
    {
        private readonly string _rootPath = Path.Combine(Path.GetTempPath(), "BimQaQcTests", Guid.NewGuid().ToString("N"));

        [Fact]
        public void LoadOrCreate_ReturnsUsableDefaultSettings()
        {
            var repository = new SettingsRepository(_rootPath);

            var settings = repository.LoadOrCreate();

            settings.ProfileDirectory.Should().EndWith(Path.Combine("BimQaQc", "Profiles"));
            settings.HistoryDirectory.Should().EndWith(Path.Combine("BimQaQc", "History"));
            settings.ReportDirectory.Should().EndWith(Path.Combine("BimQaQc", "Reports"));
            settings.DefaultProfileId.Should().Be("general-model-qa");
            settings.OpenHtmlReportsAfterExport.Should().BeTrue();
            settings.AutoSaveIssueState.Should().BeTrue();
        }

        [Fact]
        public void SaveAndLoad_RoundTripsUserSettings()
        {
            var repository = new SettingsRepository(_rootPath);
            var settings = repository.LoadOrCreate();
            settings.DefaultProfileId = "ifc-export-qa";
            settings.OpenHtmlReportsAfterExport = false;
            settings.AutoSaveIssueState = false;

            repository.Save(settings);
            var loaded = repository.LoadOrCreate();

            loaded.DefaultProfileId.Should().Be("ifc-export-qa");
            loaded.OpenHtmlReportsAfterExport.Should().BeFalse();
            loaded.AutoSaveIssueState.Should().BeFalse();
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
