using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using BimQaQc.Core.History;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;
using BimQaQc.Core.Scoring;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.ExternalEvents.Requests;
using BimQaQc.Infrastructure.Persistence;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public enum DashboardState
    {
        NoDocument,
        Ready,
        Scanning,
        Cancelling,
        Results,
        PartialSuccess,
        Error
    }

    public sealed class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly RevitRequestDispatcher? _dispatcher;
        private readonly ScanHistoryRepository _scanHistoryRepository;
        private CancellationTokenSource? _scanCancellation;
        private DashboardState _dashboardState;
        private QaProfile _selectedProfile = new QaProfile();
        private ScanScope _selectedScope = ScanScope.WholeModel;
        private ScanResult? _scanResult;
        private ModelHealthScore _modelHealthScore = new ModelHealthScore();
        private string _progressLabel = "Ready to scan.";
        private double _progressPercentage;
        private string? _errorMessage;
        private int _currentIssueCount;
        private int _previousIssueCount;
        private int _fixedCount;
        private int _newCount;
        private int _remainingCount;
        private int _repeatedCount;
        private int _scoreDelta;
        private bool _hasPreviousResult;
        private string _lastProjectGuid = "local-project";

        public DashboardViewModel(
            RevitRequestDispatcher? dispatcher = null,
            ScanHistoryRepository? scanHistoryRepository = null)
        {
            _dispatcher = dispatcher;
            _scanHistoryRepository = scanHistoryRepository ?? new ScanHistoryRepository();
            Profiles = new ObservableCollection<QaProfile>(CreateDefaultProfiles());
            ScanScopes = new ObservableCollection<ScanScope>
            {
                ScanScope.WholeModel,
                ScanScope.SelectedCategories,
                ScanScope.CurrentSelection
            };
            ScoreCards = new ObservableCollection<ScoreCardViewModel>();
            SeveritySummaries = new ObservableCollection<SeveritySummaryViewModel>();
            CategoryBreakdown = new ObservableCollection<CategoryBreakdownItemViewModel>();
            RecentCriticalIssues = new ObservableCollection<CriticalIssueRowViewModel>();

            _selectedProfile = Profiles.First();
            _dashboardState = dispatcher == null ? DashboardState.NoDocument : DashboardState.Ready;

            RunScanCommand = new RelayCommand(_ => QueueRunScan(), _ => CanRunScan);
            CancelScanCommand = new RelayCommand(_ => CancelScan(), _ => IsScanning);
            ChangeProfileCommand = new RelayCommand(parameter =>
            {
                if (parameter is QaProfile profile)
                {
                    SelectedProfile = profile;
                }
            }, _ => !IsScanning);

            RefreshDashboardCards(null);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public event Action<ScanResult>? ScanCompleted;

        public ObservableCollection<QaProfile> Profiles { get; }

        public ObservableCollection<ScanScope> ScanScopes { get; }

        public ObservableCollection<ScoreCardViewModel> ScoreCards { get; }

        public ObservableCollection<SeveritySummaryViewModel> SeveritySummaries { get; }

        public ObservableCollection<CategoryBreakdownItemViewModel> CategoryBreakdown { get; }

        public ObservableCollection<CriticalIssueRowViewModel> RecentCriticalIssues { get; }

        public ICommand RunScanCommand { get; }

        public ICommand CancelScanCommand { get; }

        public ICommand ChangeProfileCommand { get; }

        public string ProjectTitle => "BIM QA/QC Inspector";

        public DashboardState DashboardState
        {
            get => _dashboardState;
            private set
            {
                if (_dashboardState == value)
                {
                    return;
                }

                _dashboardState = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsScanning));
                OnPropertyChanged(nameof(HasResults));
                OnPropertyChanged(nameof(HasError));
                OnPropertyChanged(nameof(HasNoDocument));
                OnPropertyChanged(nameof(DocumentState));
                OnPropertyChanged(nameof(StatusText));
                RaiseCommandStates();
            }
        }

        public QaProfile SelectedProfile
        {
            get => _selectedProfile;
            set
            {
                if (_selectedProfile == value || value == null)
                {
                    return;
                }

                _selectedProfile = value;
                OnPropertyChanged();
            }
        }

        public ScanScope SelectedScope
        {
            get => _selectedScope;
            set
            {
                if (_selectedScope == value)
                {
                    return;
                }

                _selectedScope = value;
                OnPropertyChanged();
            }
        }

        public ScanResult? ScanResult
        {
            get => _scanResult;
            private set
            {
                if (_scanResult == value)
                {
                    return;
                }

                _scanResult = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasResults));
            }
        }

        public ModelHealthScore ModelHealthScore
        {
            get => _modelHealthScore;
            private set
            {
                _modelHealthScore = value ?? new ModelHealthScore();
                OnPropertyChanged();
            }
        }

        public bool IsScanning => DashboardState == DashboardState.Scanning || DashboardState == DashboardState.Cancelling;

        public bool HasResults => ScanResult != null && (DashboardState == DashboardState.Results || DashboardState == DashboardState.PartialSuccess);

        public bool HasError => DashboardState == DashboardState.Error;

        public bool HasNoDocument => DashboardState == DashboardState.NoDocument;

        public string DocumentState => HasNoDocument ? "No Document" : "Ready";

        public string StatusText => DashboardState.ToString();

        public string LastProjectGuid
        {
            get => _lastProjectGuid;
            private set
            {
                if (_lastProjectGuid == value)
                {
                    return;
                }

                _lastProjectGuid = string.IsNullOrWhiteSpace(value) ? "local-project" : value;
                OnPropertyChanged();
            }
        }

        public bool HasPreviousResult
        {
            get => _hasPreviousResult;
            private set
            {
                if (_hasPreviousResult == value)
                {
                    return;
                }

                _hasPreviousResult = value;
                OnPropertyChanged();
            }
        }

        public int CurrentIssueCount
        {
            get => _currentIssueCount;
            private set
            {
                if (_currentIssueCount == value)
                {
                    return;
                }

                _currentIssueCount = value;
                OnPropertyChanged();
            }
        }

        public int PreviousIssueCount
        {
            get => _previousIssueCount;
            private set
            {
                if (_previousIssueCount == value)
                {
                    return;
                }

                _previousIssueCount = value;
                OnPropertyChanged();
            }
        }

        public int FixedCount
        {
            get => _fixedCount;
            private set
            {
                if (_fixedCount == value)
                {
                    return;
                }

                _fixedCount = value;
                OnPropertyChanged();
            }
        }

        public int NewCount
        {
            get => _newCount;
            private set
            {
                if (_newCount == value)
                {
                    return;
                }

                _newCount = value;
                OnPropertyChanged();
            }
        }

        public int RemainingCount
        {
            get => _remainingCount;
            private set
            {
                if (_remainingCount == value)
                {
                    return;
                }

                _remainingCount = value;
                OnPropertyChanged();
            }
        }

        public int RepeatedCount
        {
            get => _repeatedCount;
            private set
            {
                if (_repeatedCount == value)
                {
                    return;
                }

                _repeatedCount = value;
                OnPropertyChanged();
            }
        }

        public int ScoreDelta
        {
            get => _scoreDelta;
            private set
            {
                if (_scoreDelta == value)
                {
                    return;
                }

                _scoreDelta = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ScoreDeltaText));
            }
        }

        public string ScoreDeltaText => ScoreDelta > 0
            ? "+" + ScoreDelta.ToString(CultureInfo.InvariantCulture)
            : ScoreDelta.ToString(CultureInfo.InvariantCulture);

        public double ProgressPercentage
        {
            get => _progressPercentage;
            private set
            {
                var bounded = Math.Max(0, Math.Min(100, value));
                if (Math.Abs(_progressPercentage - bounded) < 0.01)
                {
                    return;
                }

                _progressPercentage = bounded;
                OnPropertyChanged();
            }
        }

        public string ProgressLabel
        {
            get => _progressLabel;
            private set
            {
                if (_progressLabel == value)
                {
                    return;
                }

                _progressLabel = value;
                OnPropertyChanged();
            }
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            private set
            {
                if (_errorMessage == value)
                {
                    return;
                }

                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public int MaxCategoryIssueCount => CategoryBreakdown.Count == 0
            ? 1
            : Math.Max(1, CategoryBreakdown.Max(item => item.IssueCount));

        private bool CanRunScan => _dispatcher != null && !IsScanning;

        public void HandleRevitResponse(RevitRequestResponse response)
        {
            if (response == null || response.RequestName != "RunScan")
            {
                return;
            }

            if (response.Type == "OperationProgress")
            {
                ApplyProgress(response);
                return;
            }

            if (response.Type == "OperationCompleted")
            {
                ApplyCompleted(response);
                return;
            }

            if (response.Type == "ActionFailed")
            {
                ApplyFailed(response);
            }
        }

        private void QueueRunScan()
        {
            if (_dispatcher == null)
            {
                DashboardState = DashboardState.NoDocument;
                ErrorMessage = "Open a project document before running a scan.";
                ProgressLabel = ErrorMessage;
                return;
            }

            _scanCancellation?.Dispose();
            _scanCancellation = new CancellationTokenSource();
            ErrorMessage = null;
            ProgressPercentage = 0;
            ProgressLabel = "Queueing scan request.";
            DashboardState = DashboardState.Scanning;

            var scanOptions = new ScanOptions
            {
                ProfileId = SelectedProfile.Id,
                Scope = SelectedScope
            };

            var enqueueResult = _dispatcher.Enqueue(new RunScanRequest(
                scanOptions,
                cancellationToken: _scanCancellation.Token));

            if (!enqueueResult.Success)
            {
                ErrorMessage = enqueueResult.Message ?? "Run scan request was rejected.";
                ProgressLabel = ErrorMessage;
                DashboardState = DashboardState.Error;
            }
        }

        private void CancelScan()
        {
            if (!IsScanning)
            {
                return;
            }

            _scanCancellation?.Cancel();
            DashboardState = DashboardState.Cancelling;
            ProgressLabel = "Cancellation requested. Waiting for Revit to finish the current batch.";
        }

        private void ApplyProgress(RevitRequestResponse response)
        {
            DashboardState = DashboardState.Cancelling == DashboardState
                ? DashboardState.Cancelling
                : DashboardState.Scanning;

            ProgressLabel = response.Message;

            var percentage = ReadDouble(response.Payload, "percentage");
            if (percentage.HasValue)
            {
                ProgressPercentage = percentage.Value;
            }
            else if (response.Message.IndexOf("evaluating", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ProgressPercentage = Math.Max(ProgressPercentage, 95);
            }
        }

        private void ApplyCompleted(RevitRequestResponse response)
        {
            var result = ExtractScanResult(response.Payload);
            if (result == null)
            {
                ErrorMessage = "Scan completed but the result payload was missing.";
                DashboardState = DashboardState.Error;
                ProgressLabel = ErrorMessage;
                return;
            }

            var projectGuid = ReadString(response.Payload, "projectGuid") ?? "local-project";
            var projectName = ReadString(response.Payload, "projectName") ?? "Unknown Project";
            LastProjectGuid = projectGuid;
            var comparison = BuildAndPersistComparison(projectGuid, projectName, result);
            ScanResult = result;
            ApplyScanComparison(comparison);
            ProgressPercentage = 100;
            ProgressLabel = response.Message;
            ErrorMessage = null;
            DashboardState = DashboardState.Results;
            RefreshDashboardCards(result);
            ScanCompleted?.Invoke(result);
        }

        private ScanComparisonResult BuildAndPersistComparison(string projectGuid, string projectName, ScanResult result)
        {
            try
            {
                var previousScan = _scanHistoryRepository.LoadLatest(projectGuid);
                var comparison = ScanComparisonService.Compare(previousScan, result);
                _scanHistoryRepository.Save(projectGuid, projectName, result);
                return comparison;
            }
            catch (Exception)
            {
                return ScanComparisonService.Compare(ScanResult, result);
            }
        }

        private void ApplyScanComparison(ScanComparisonResult comparison)
        {
            HasPreviousResult = comparison.HasPreviousScan;
            PreviousIssueCount = comparison.PreviousIssueCount;
            CurrentIssueCount = comparison.CurrentIssueCount;
            FixedCount = comparison.FixedCount;
            NewCount = comparison.NewCount;
            RemainingCount = comparison.RemainingCount;
            RepeatedCount = comparison.RepeatedCount;
            ScoreDelta = comparison.ScoreDelta;
        }

        private void ApplyFailed(RevitRequestResponse response)
        {
            var cancelled = ReadBool(response.Payload, "cancelled") ||
                response.Message.IndexOf("cancel", StringComparison.OrdinalIgnoreCase) >= 0;

            if (cancelled)
            {
                ProgressLabel = "Scan cancelled.";
                ErrorMessage = null;
                DashboardState = ScanResult == null ? DashboardState.Ready : DashboardState.Results;
                return;
            }

            ErrorMessage = response.Message;
            ProgressLabel = response.Message;
            DashboardState = DashboardState.Error;
        }

        private void RefreshDashboardCards(ScanResult? result)
        {
            var score = result?.HealthScore ?? new ModelHealthScore();
            ModelHealthScore = score;

            ScoreCards.Clear();
            ScoreCards.Add(new ScoreCardViewModel("Overall Model Health", score.OverallScore, "Composite QA score", "#0696D7"));
            ScoreCards.Add(new ScoreCardViewModel("Data Completeness", score.DataCompleteness, "Required data coverage", "#007CB3"));
            ScoreCards.Add(new ScoreCardViewModel("Naming Compliance", score.NamingCompliance, "Names and identifiers", "#3F4850"));
            ScoreCards.Add(new ScoreCardViewModel("Documentation Readiness", score.DocumentationReadiness, "Sheets, views, and notes", "#894D00"));
            ScoreCards.Add(new ScoreCardViewModel("Delivery Readiness", score.DeliveryReadiness, "Handover confidence", "#2E7D32"));

            var issues = result?.Issues ?? new List<QaIssue>();
            SeveritySummaries.Clear();
            SeveritySummaries.Add(new SeveritySummaryViewModel("Error", "Errors", issues.Count(issue => issue.Severity == IssueSeverity.Error), "!", "#BA1A1A"));
            SeveritySummaries.Add(new SeveritySummaryViewModel("Warning", "Warnings", issues.Count(issue => issue.Severity == IssueSeverity.Warning), "!", "#AD6200"));
            SeveritySummaries.Add(new SeveritySummaryViewModel("Info", "Info", issues.Count(issue => issue.Severity == IssueSeverity.Info), "i", "#0696D7"));

            RefreshCategoryBreakdown(score, issues);
            RefreshCriticalIssues(issues);
        }

        private void RefreshCategoryBreakdown(ModelHealthScore score, IReadOnlyCollection<QaIssue> issues)
        {
            CategoryBreakdown.Clear();

            var scoreRows = score.CategoryScores
                .Where(item => !string.IsNullOrWhiteSpace(item.Category))
                .Select(item => new CategoryBreakdownItemViewModel(
                    item.Category,
                    item.ErrorCount,
                    item.WarningCount,
                    item.InfoCount,
                    item.Score))
                .ToList();

            if (scoreRows.Count == 0)
            {
                scoreRows = issues
                    .GroupBy(issue => string.IsNullOrWhiteSpace(issue.Category) ? "Uncategorized" : issue.Category)
                    .OrderByDescending(group => group.Count())
                    .Select(group => new CategoryBreakdownItemViewModel(
                        group.Key,
                        group.Count(issue => issue.Severity == IssueSeverity.Error),
                        group.Count(issue => issue.Severity == IssueSeverity.Warning),
                        group.Count(issue => issue.Severity == IssueSeverity.Info),
                        100))
                    .ToList();
            }

            foreach (var row in scoreRows.Take(6))
            {
                CategoryBreakdown.Add(row);
            }

            OnPropertyChanged(nameof(MaxCategoryIssueCount));
        }

        private void RefreshCriticalIssues(IEnumerable<QaIssue> issues)
        {
            RecentCriticalIssues.Clear();

            foreach (var issue in issues
                .OrderBy(issue => issue.Severity == IssueSeverity.Error ? 0 : issue.Severity == IssueSeverity.Warning ? 1 : 2)
                .ThenByDescending(issue => issue.CreatedAtUtc)
                .Take(5))
            {
                RecentCriticalIssues.Add(new CriticalIssueRowViewModel(issue));
            }
        }

        private static ScanResult? ExtractScanResult(object? payload)
        {
            if (payload is ScanResult directResult)
            {
                return directResult;
            }

            return ReadObject(payload, "scanResult") as ScanResult;
        }

        private static object? ReadObject(object? payload, string propertyName)
        {
            if (payload == null)
            {
                return null;
            }

            return payload
                .GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)
                ?.GetValue(payload);
        }

        private static double? ReadDouble(object? payload, string propertyName)
        {
            var value = ReadObject(payload, propertyName);
            if (value == null)
            {
                return null;
            }

            if (value is double doubleValue)
            {
                return doubleValue;
            }

            if (double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static bool ReadBool(object? payload, string propertyName)
        {
            var value = ReadObject(payload, propertyName);
            return value is bool boolValue && boolValue;
        }

        private static string? ReadString(object? payload, string propertyName)
        {
            var value = ReadObject(payload, propertyName);
            return value == null ? null : Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private void RaiseCommandStates()
        {
            if (RunScanCommand is RelayCommand runScan)
            {
                runScan.RaiseCanExecuteChanged();
            }

            if (CancelScanCommand is RelayCommand cancelScan)
            {
                cancelScan.RaiseCanExecuteChanged();
            }

            if (ChangeProfileCommand is RelayCommand changeProfile)
            {
                changeProfile.RaiseCanExecuteChanged();
            }
        }

        private static IEnumerable<QaProfile> CreateDefaultProfiles()
        {
            yield return new QaProfile
            {
                Id = "general-model-qa",
                Name = "General Model QA",
                Description = "Baseline model data, naming, and documentation checks."
            };
            yield return new QaProfile
            {
                Id = "pre-delivery-qa",
                Name = "Pre-Delivery QA",
                Description = "Checks before model handover."
            };
            yield return new QaProfile
            {
                Id = "coordination-qa",
                Name = "Coordination QA",
                Description = "BIM coordination and interdisciplinary checks."
            };
            yield return new QaProfile
            {
                Id = "ifc-export-qa",
                Name = "IFC Export QA",
                Description = "Readiness checks for IFC export."
            };
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public sealed class ScoreCardViewModel
    {
        public ScoreCardViewModel(string scoreLabel, int scoreValue, string detailText, string accentBrush)
        {
            ScoreLabel = scoreLabel;
            ScoreValue = Math.Max(0, Math.Min(100, scoreValue));
            DetailText = detailText;
            AccentBrush = accentBrush;
        }

        public string ScoreLabel { get; }

        public int ScoreValue { get; }

        public string DetailText { get; }

        public string AccentBrush { get; }
    }

    public sealed class SeveritySummaryViewModel
    {
        public SeveritySummaryViewModel(string severity, string label, int count, string icon, string accentBrush)
        {
            Severity = severity;
            Label = label;
            Count = count;
            Icon = icon;
            AccentBrush = accentBrush;
        }

        public string Severity { get; }

        public string Label { get; }

        public int Count { get; }

        public string Icon { get; }

        public string AccentBrush { get; }
    }

    public sealed class CategoryBreakdownItemViewModel
    {
        public CategoryBreakdownItemViewModel(string category, int errorCount, int warningCount, int infoCount, int score)
        {
            Category = category;
            ErrorCount = errorCount;
            WarningCount = warningCount;
            InfoCount = infoCount;
            Score = Math.Max(0, Math.Min(100, score));
        }

        public string Category { get; }

        public int ErrorCount { get; }

        public int WarningCount { get; }

        public int InfoCount { get; }

        public int IssueCount => ErrorCount + WarningCount + InfoCount;

        public int Score { get; }
    }

    public sealed class CriticalIssueRowViewModel
    {
        public CriticalIssueRowViewModel(QaIssue issue)
        {
            Severity = issue.Severity.ToString();
            Title = issue.Title;
            Category = issue.Category;
            ElementId = issue.ElementId.ToString(CultureInfo.InvariantCulture);
            Discipline = issue.AssignedDiscipline.ToString();
            ActionText = issue.FixSuggestion ?? "Review";
        }

        public string Severity { get; }

        public string Title { get; }

        public string Category { get; }

        public string ElementId { get; }

        public string Discipline { get; }

        public string ActionText { get; }
    }
}
