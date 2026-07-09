using System;
using System.IO;
using BimQaQc.Infrastructure.Persistence;

namespace BimQaQc.Infrastructure.Settings
{
    public sealed class SettingsRepository
    {
        private const string FileName = "settings.json";

        private readonly string _settingsPath;
        private readonly JsonFileStore _store;

        public SettingsRepository(string? rootPath = null, JsonFileStore? store = null)
        {
            var root = string.IsNullOrWhiteSpace(rootPath)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "BimQaQc")
                : rootPath!;

            _settingsPath = Path.Combine(root, FileName);
            _store = store ?? new JsonFileStore();
        }

        public string SettingsPath => _settingsPath;

        public AppSettings LoadOrCreate()
        {
            var settings = _store.Read<AppSettings>(_settingsPath) ?? AppSettings.CreateDefault();
            settings.Normalize();

            if (!File.Exists(_settingsPath))
            {
                Save(settings);
            }

            return settings;
        }

        public void Save(AppSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            settings.Normalize();
            Directory.CreateDirectory(settings.ProfileDirectory);
            Directory.CreateDirectory(settings.HistoryDirectory);
            Directory.CreateDirectory(settings.ReportDirectory);
            _store.Write(_settingsPath, settings);
        }
    }
}
