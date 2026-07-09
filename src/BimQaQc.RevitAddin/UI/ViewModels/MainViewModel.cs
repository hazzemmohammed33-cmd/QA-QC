using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BimQaQc.Core.Reports;
using BimQaQc.Infrastructure.Files;
using BimQaQc.Infrastructure.Persistence;
using BimQaQc.Infrastructure.Settings;
using BimQaQc.RevitAddin.ExternalEvents;
using Microsoft.Win32;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class MainViewModel : INotifyPropertyChanged
    {
        private const string CsvReportFormat = "CSV";
        private const string HtmlReportFormat = "HTML";
        private NavigationItemViewModel _activeNavigationItem;
        private string _operationState = "No scan running";
        private string? _lastMessage;
        private string _selectedReportFormat = HtmlReportFormat;

        public MainViewModel(RevitRequestDispatcher? dispatcher = null)
        {
            Settings = new SettingsViewModel();
            Dashboard = new DashboardViewModel(dispatcher, new ScanHistoryRepository(Settings.HistoryDirectory));
            Issues = new IssuesViewModel(
                dispatcher,
                new IssueStatePersistenceService(new IssueStatusRepository(Settings.HistoryDirectory)),
                () => Settings.AutoSaveIssueState);
            RuleBuilder = new RuleBuilderViewModel(dispatcher, new ProfileFileStore(Settings.ProfileDirectory));
            ReportFormats = new ObservableCollection<string>
            {
                CsvReportFormat,
                HtmlReportFormat
            };

            Dashboard.ScanCompleted += result =>
            {
                Issues.SetProjectContext(Dashboard.LastProjectGuid);
                Issues.SetIssues(result.Issues);
                RaiseExportCanExecuteChanged();
            };

            Settings.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(SettingsViewModel.OpenHtmlReportsAfterExport))
                {
                    OnPropertyChanged(nameof(OpenHtmlAfterExport));
                }
            };

            Dashboard.PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(DashboardViewModel.DocumentState))
                {
                    OnPropertyChanged(nameof(DocumentState));
                }

                if (args.PropertyName == nameof(DashboardViewModel.ProgressLabel))
                {
                    OperationState = Dashboard.ProgressLabel;
                }
            };

            NavigationItems = new ObservableCollection<NavigationItemViewModel>
            {
                new NavigationItemViewModel(InspectorViewKind.Dashboard, "Dashboard", "D", "Model health overview and scan summary"),
                new NavigationItemViewModel(InspectorViewKind.Issues, "Issues", "I", "Review and navigate QA/QC findings"),
                new NavigationItemViewModel(InspectorViewKind.RuleBuilder, "Rules", "B", "Build and validate inspection rules"),
                new NavigationItemViewModel(InspectorViewKind.Settings, "Settings", "S", "Profiles, storage, and add-in options")
            };

            _activeNavigationItem = NavigationItems.First();
            NavigateCommand = new RelayCommand(parameter =>
            {
                if (parameter is NavigationItemViewModel item)
                {
                    ActiveNavigationItem = item;
                }
            });

            RunScanCommand = Dashboard.RunScanCommand;
            ExportReportCommand = new RelayCommand(parameter => ExportReport(parameter as string), _ => Dashboard.ScanResult != null);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public DashboardViewModel Dashboard { get; }

        public IssuesViewModel Issues { get; }

        public RuleBuilderViewModel RuleBuilder { get; }

        public SettingsViewModel Settings { get; }

        public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }

        public ObservableCollection<string> ReportFormats { get; }

        public ICommand NavigateCommand { get; }

        public ICommand RunScanCommand { get; }

        public ICommand ExportReportCommand { get; }

        public NavigationItemViewModel ActiveNavigationItem
        {
            get => _activeNavigationItem;
            private set
            {
                if (_activeNavigationItem == value)
                {
                    return;
                }

                _activeNavigationItem = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ActiveTitle));
                OnPropertyChanged(nameof(ActiveDescription));
                OnPropertyChanged(nameof(ActiveContent));
            }
        }

        public string ActiveTitle => ActiveNavigationItem.Title;

        public string ActiveDescription => ActiveNavigationItem.Description;

        public object ActiveContent => ActiveNavigationItem.Kind == InspectorViewKind.Issues
            ? Issues
            : ActiveNavigationItem.Kind == InspectorViewKind.RuleBuilder
                ? RuleBuilder
            : ActiveNavigationItem.Kind == InspectorViewKind.Settings
                ? Settings
            : Dashboard;

        public string SelectedReportFormat
        {
            get => _selectedReportFormat;
            set
            {
                var normalized = NormalizeReportFormat(value);
                if (_selectedReportFormat == normalized)
                {
                    return;
                }

                _selectedReportFormat = normalized;
                OnPropertyChanged();
            }
        }

        public bool OpenHtmlAfterExport
        {
            get => Settings.OpenHtmlReportsAfterExport;
            set
            {
                if (Settings.OpenHtmlReportsAfterExport == value)
                {
                    return;
                }

                Settings.OpenHtmlReportsAfterExport = value;
                OnPropertyChanged();
            }
        }

        public string DocumentState => Dashboard.DocumentState;

        public string OperationState
        {
            get => _operationState;
            private set
            {
                if (_operationState == value)
                {
                    return;
                }

                _operationState = value;
                OnPropertyChanged();
            }
        }

        public string? LastMessage
        {
            get => _lastMessage;
            private set
            {
                if (_lastMessage == value)
                {
                    return;
                }

                _lastMessage = value;
                OnPropertyChanged();
            }
        }

        public void HandleRevitResponse(object response)
        {
            if (response is RevitRequestResponse requestResponse)
            {
                Dashboard.HandleRevitResponse(requestResponse);
                Issues.HandleRevitResponse(requestResponse);
                RuleBuilder.HandleRevitResponse(requestResponse);
                LastMessage = requestResponse.Message;
                OperationState = requestResponse.Message;
                return;
            }

            LastMessage = "Received an unknown response from Revit.";
            OperationState = LastMessage;
        }

        private void ExportReport(string? requestedFormat)
        {
            var scanResult = Dashboard.ScanResult;
            if (scanResult == null)
            {
                OperationState = "Run a scan before exporting a report.";
                return;
            }

            var format = NormalizeReportFormat(requestedFormat);
            SelectedReportFormat = format;

            var dialog = new SaveFileDialog
            {
                Title = "Export BIM QA/QC Report",
                FileName = BuildDefaultReportFileName(format),
                DefaultExt = format == CsvReportFormat ? ".csv" : ".html",
                InitialDirectory = Directory.Exists(Settings.ReportDirectory) ? Settings.ReportDirectory : null,
                Filter = format == CsvReportFormat
                    ? "CSV report (*.csv)|*.csv"
                    : "HTML report (*.html)|*.html"
            };

            if (dialog.ShowDialog() != true)
            {
                OperationState = "Report export cancelled.";
                return;
            }

            try
            {
                var report = ReportModel.FromScanResult(scanResult, "Unknown Project", "Unknown Model", "2024");
                if (format == CsvReportFormat)
                {
                    new CsvReportWriter().WriteToFile(report, dialog.FileName);
                }
                else
                {
                    new HtmlReportWriter().WriteToFile(report, dialog.FileName);
                    if (OpenHtmlAfterExport)
                    {
                        Process.Start(dialog.FileName);
                    }
                }

                OperationState = "Report exported: " + Path.GetFileName(dialog.FileName);
            }
            catch (Exception exception)
            {
                OperationState = "Report export failed: " + exception.Message;
            }
        }

        private static string NormalizeReportFormat(string? format)
        {
            return string.Equals(format, CsvReportFormat, StringComparison.OrdinalIgnoreCase)
                ? CsvReportFormat
                : HtmlReportFormat;
        }

        private static string BuildDefaultReportFileName(string format)
        {
            var extension = format == CsvReportFormat ? "csv" : "html";
            return "bim-qa-qc-report-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + "." + extension;
        }

        private void RaiseExportCanExecuteChanged()
        {
            if (ExportReportCommand is RelayCommand exportReport)
            {
                exportReport.RaiseCanExecuteChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
