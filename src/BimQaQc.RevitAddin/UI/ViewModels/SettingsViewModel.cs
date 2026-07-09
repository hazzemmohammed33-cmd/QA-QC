using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BimQaQc.Infrastructure.Settings;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly SettingsRepository _repository;
        private string _profileDirectory = string.Empty;
        private string _historyDirectory = string.Empty;
        private string _reportDirectory = string.Empty;
        private string _defaultProfileId = "general-model-qa";
        private bool _openHtmlReportsAfterExport = true;
        private bool _autoSaveIssueState = true;
        private string _statusText = "Settings loaded.";

        public SettingsViewModel(SettingsRepository? repository = null)
        {
            _repository = repository ?? new SettingsRepository();
            SaveSettingsCommand = new RelayCommand(_ => SaveSettings());
            ResetDefaultsCommand = new RelayCommand(_ => ResetDefaults());
            OpenFolderCommand = new RelayCommand(OpenFolder);
            ApplySettings(_repository.LoadOrCreate());
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ICommand SaveSettingsCommand { get; }

        public ICommand ResetDefaultsCommand { get; }

        public ICommand OpenFolderCommand { get; }

        public string ProfileDirectory
        {
            get => _profileDirectory;
            set => SetValue(ref _profileDirectory, value ?? string.Empty);
        }

        public string HistoryDirectory
        {
            get => _historyDirectory;
            set => SetValue(ref _historyDirectory, value ?? string.Empty);
        }

        public string ReportDirectory
        {
            get => _reportDirectory;
            set => SetValue(ref _reportDirectory, value ?? string.Empty);
        }

        public string DefaultProfileId
        {
            get => _defaultProfileId;
            set => SetValue(ref _defaultProfileId, value ?? string.Empty);
        }

        public bool OpenHtmlReportsAfterExport
        {
            get => _openHtmlReportsAfterExport;
            set => SetValue(ref _openHtmlReportsAfterExport, value);
        }

        public bool AutoSaveIssueState
        {
            get => _autoSaveIssueState;
            set => SetValue(ref _autoSaveIssueState, value);
        }

        public string StatusText
        {
            get => _statusText;
            private set => SetValue(ref _statusText, value ?? string.Empty);
        }

        public AppSettings ToSettings()
        {
            return new AppSettings
            {
                ProfileDirectory = ProfileDirectory,
                HistoryDirectory = HistoryDirectory,
                ReportDirectory = ReportDirectory,
                DefaultProfileId = DefaultProfileId,
                OpenHtmlReportsAfterExport = OpenHtmlReportsAfterExport,
                AutoSaveIssueState = AutoSaveIssueState
            };
        }

        private void SaveSettings()
        {
            try
            {
                _repository.Save(ToSettings());
                StatusText = "Settings saved.";
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is ArgumentException)
            {
                StatusText = "Settings save failed: " + exception.Message;
            }
        }

        private void ResetDefaults()
        {
            ApplySettings(AppSettings.CreateDefault());
            SaveSettings();
            StatusText = "Settings reset to defaults.";
        }

        private void OpenFolder(object parameter)
        {
            var key = Convert.ToString(parameter, System.Globalization.CultureInfo.InvariantCulture);
            var path = string.Equals(key, "profiles", StringComparison.OrdinalIgnoreCase)
                ? ProfileDirectory
                : string.Equals(key, "history", StringComparison.OrdinalIgnoreCase)
                    ? HistoryDirectory
                    : ReportDirectory;

            try
            {
                Directory.CreateDirectory(path);
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                StatusText = "Folder opened.";
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is InvalidOperationException)
            {
                StatusText = "Could not open folder: " + exception.Message;
            }
        }

        private void ApplySettings(AppSettings settings)
        {
            settings.Normalize();
            ProfileDirectory = settings.ProfileDirectory;
            HistoryDirectory = settings.HistoryDirectory;
            ReportDirectory = settings.ReportDirectory;
            DefaultProfileId = settings.DefaultProfileId;
            OpenHtmlReportsAfterExport = settings.OpenHtmlReportsAfterExport;
            AutoSaveIssueState = settings.AutoSaveIssueState;
        }

        private void SetValue<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(field, value))
            {
                return;
            }

            field = value;
            OnPropertyChanged(propertyName);
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
