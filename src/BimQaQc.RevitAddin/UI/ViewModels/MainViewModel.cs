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
        private string _projectName = "Unknown Project";
        private string _modelFileName = "Unknown Model";

        public MainViewModel(
            RevitRequestDispatcher? dispatcher = null,
            string? projectName = null,
            string? modelFileName = null,
            string? projectGuid = null)
        {
            Settings = new SettingsViewModel();
            Dashboard = new DashboardViewModel(dispatcher, new ScanHistoryRepository(Settings.HistoryDirectory));
            RunScan = new RunScanViewModel(Dashboard, ShowDashboard);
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
            UpdateDocumentContext(projectName, modelFileName);
            Dashboard.SetProjectContext(projectGuid);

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
                new NavigationItemViewModel(InspectorViewKind.Dashboard, "Dashboard", "\uE80F", "Model health overview and scan summary"),
                new NavigationItemViewModel(InspectorViewKind.RunScan, "Run Scan", "\uE768", "Run model QA/QC scan"),
                new NavigationItemViewModel(InspectorViewKind.Issues, "Issues", "\uE783", "Review and navigate QA/QC findings"),
                new NavigationItemViewModel(InspectorViewKind.RuleBuilder, "Profiles", "\uE8F1", "Build and validate inspection rules"),
                new NavigationItemViewModel(InspectorViewKind.Settings, "Settings", "\uE713", "Profiles, storage, and add-in options")
            };
            PrimaryNavigationItems = new ObservableCollection<NavigationItemViewModel>(NavigationItems.Take(4));
            SettingsNavigationItem = NavigationItems.Last();

            _activeNavigationItem = NavigationItems.First();
            _activeNavigationItem.IsActive = true;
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

        public RunScanViewModel RunScan { get; }

        public IssuesViewModel Issues { get; }

        public RuleBuilderViewModel RuleBuilder { get; }

        public SettingsViewModel Settings { get; }

        public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }

        public ObservableCollection<NavigationItemViewModel> PrimaryNavigationItems { get; }

        public NavigationItemViewModel SettingsNavigationItem { get; }

        public ObservableCollection<string> ReportFormats { get; }

        public string ProjectName => _projectName;

        public string ModelFileName => _modelFileName;

        public string ProjectHeaderTitle => ProjectName + " - BIM Model";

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

                _activeNavigationItem.IsActive = false;
                _activeNavigationItem = value;
                _activeNavigationItem.IsActive = true;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ActiveTitle));
                OnPropertyChanged(nameof(ActiveDescription));
                OnPropertyChanged(nameof(ActiveContent));
            }
        }

        public string ActiveTitle => ActiveNavigationItem.Title;

        public string ActiveDescription => ActiveNavigationItem.Description;

        public object ActiveContent => ActiveNavigationItem.Kind == InspectorViewKind.Dashboard
            ? Dashboard
            : ActiveNavigationItem.Kind == InspectorViewKind.RunScan
                ? RunScan
                : ActiveNavigationItem.Kind == InspectorViewKind.Issues
                    ? Issues
                    : ActiveNavigationItem.Kind == InspectorViewKind.RuleBuilder
                        ? RuleBuilder
                    : Settings;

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

        public void UpdateDocumentContext(string? projectName, string? modelFileName)
        {
            UpdateDocumentContext(projectName, modelFileName, null);
        }

        public void UpdateDocumentContext(string? projectName, string? modelFileName, string? projectGuid)
        {
            var nextProjectName = NormalizeHeaderText(projectName, "Unknown Project");
            var nextModelFileName = NormalizeHeaderText(modelFileName, "Unknown Model");
            var projectChanged = !string.Equals(_projectName, nextProjectName, StringComparison.Ordinal);
            var modelChanged = !string.Equals(_modelFileName, nextModelFileName, StringComparison.Ordinal);

            if (!projectChanged && !modelChanged && string.IsNullOrWhiteSpace(projectGuid))
            {
                return;
            }

            _projectName = nextProjectName;
            _modelFileName = nextModelFileName;

            if (projectChanged)
            {
                OnPropertyChanged(nameof(ProjectName));
                OnPropertyChanged(nameof(ProjectHeaderTitle));
            }

            if (modelChanged)
            {
                OnPropertyChanged(nameof(ModelFileName));
            }

            if (!string.IsNullOrWhiteSpace(projectGuid))
            {
                Dashboard.SetProjectContext(projectGuid);
            }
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

        private static string NormalizeHeaderText(string? value, string fallback)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return fallback;
            }

            return value!.Trim();
        }

        private void RaiseExportCanExecuteChanged()
        {
            if (ExportReportCommand is RelayCommand exportReport)
            {
                exportReport.RaiseCanExecuteChanged();
            }
        }

        private void ShowDashboard()
        {
            var dashboardItem = NavigationItems.FirstOrDefault(item => item.Kind == InspectorViewKind.Dashboard);
            if (dashboardItem != null)
            {
                ActiveNavigationItem = dashboardItem;
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
