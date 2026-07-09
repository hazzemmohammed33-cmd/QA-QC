using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using BimQaQc.Core.Fixes;
using BimQaQc.Core.Issues;
using BimQaQc.Infrastructure.Persistence;
using BimQaQc.RevitAddin.UI;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.ExternalEvents.Requests;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public enum IssuesState
    {
        Empty,
        Loaded,
        FilteredEmpty,
        StaleElement
    }

    public sealed class IssuesViewModel : INotifyPropertyChanged
    {
        private const string AllFilter = "All";
        private readonly RevitRequestDispatcher? _dispatcher;
        private readonly IssueStatePersistenceService _issueStatePersistenceService;
        private readonly Func<bool> _shouldAutoSaveIssueState;
        private string _projectGuid = "local-project";
        private string _selectedSeverity = AllFilter;
        private string _selectedStatus = AllFilter;
        private string _selectedCategory = AllFilter;
        private string _selectedDiscipline = AllFilter;
        private string _searchText = string.Empty;
        private QaIssueViewModel? _selectedIssue;
        private IssuesState _issuesState = IssuesState.Empty;
        private string _stateMessage = "No issues found. Run a scan or adjust filters.";

        public IssuesViewModel(
            RevitRequestDispatcher? dispatcher = null,
            IssueStatePersistenceService? issueStatePersistenceService = null,
            Func<bool>? shouldAutoSaveIssueState = null)
        {
            _dispatcher = dispatcher;
            _issueStatePersistenceService = issueStatePersistenceService ?? new IssueStatePersistenceService();
            _shouldAutoSaveIssueState = shouldAutoSaveIssueState ?? (() => true);
            Issues = new ObservableCollection<QaIssueViewModel>();
            FilteredIssues = CollectionViewSource.GetDefaultView(Issues);
            FilteredIssues.Filter = FilterIssue;

            SeverityOptions = new ObservableCollection<string>(new[] { AllFilter, "Error", "Warning", "Info" });
            StatusOptions = new ObservableCollection<string>(
                new[] { AllFilter }.Concat(Enum.GetNames(typeof(IssueStatus))));
            CategoryOptions = new ObservableCollection<string>(new[] { AllFilter });
            DisciplineOptions = new ObservableCollection<string>(new[] { AllFilter });

            SelectElementCommand = new RelayCommand(parameter => QueueNavigation(parameter, true), CanNavigate);
            ZoomToElementCommand = new RelayCommand(parameter => QueueNavigation(parameter, false), CanNavigate);
            CopyElementIdCommand = new RelayCommand(CopyElementId, parameter => ResolveIssue(parameter) != null);
            ChangeStatusCommand = new RelayCommand(ChangeStatus, _ => SelectedIssue != null);
            AddNoteCommand = new RelayCommand(AddNote, _ => SelectedIssue != null);
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());
            SelectAllCommand = new RelayCommand(_ => SelectAllVisibleIssues(), _ => FilteredIssues.Cast<object>().Any());
            ApplyAutoFixCommand = new RelayCommand(_ => ApplyAutoFix(), _ => Issues.Any(issue => issue.IsSelected));
            ExportSelectionCommand = new RelayCommand(_ => StateMessage = "Export selection is planned for the report phase.", _ => Issues.Any(issue => issue.IsSelected));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<QaIssueViewModel> Issues { get; }

        public ICollectionView FilteredIssues { get; }

        public ObservableCollection<string> SeverityOptions { get; }

        public ObservableCollection<string> StatusOptions { get; }

        public ObservableCollection<string> CategoryOptions { get; }

        public ObservableCollection<string> DisciplineOptions { get; }

        public ICommand SelectElementCommand { get; }

        public ICommand ZoomToElementCommand { get; }

        public ICommand CopyElementIdCommand { get; }

        public ICommand ChangeStatusCommand { get; }

        public ICommand AddNoteCommand { get; }

        public ICommand ClearFiltersCommand { get; }

        public ICommand SelectAllCommand { get; }

        public ICommand ApplyAutoFixCommand { get; }

        public ICommand ExportSelectionCommand { get; }

        public string SelectedSeverity
        {
            get => _selectedSeverity;
            set
            {
                if (_selectedSeverity == value)
                {
                    return;
                }

                _selectedSeverity = value ?? AllFilter;
                RefreshFilters();
                OnPropertyChanged();
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (_selectedStatus == value)
                {
                    return;
                }

                _selectedStatus = value ?? AllFilter;
                RefreshFilters();
                OnPropertyChanged();
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (_selectedCategory == value)
                {
                    return;
                }

                _selectedCategory = value ?? AllFilter;
                RefreshFilters();
                OnPropertyChanged();
            }
        }

        public string SelectedDiscipline
        {
            get => _selectedDiscipline;
            set
            {
                if (_selectedDiscipline == value)
                {
                    return;
                }

                _selectedDiscipline = value ?? AllFilter;
                RefreshFilters();
                OnPropertyChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText == value)
                {
                    return;
                }

                _searchText = value ?? string.Empty;
                RefreshFilters();
                OnPropertyChanged();
            }
        }

        public QaIssueViewModel? SelectedIssue
        {
            get => _selectedIssue;
            set
            {
                if (_selectedIssue == value)
                {
                    return;
                }

                _selectedIssue = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelection));
                RaiseCommandStates();
            }
        }

        public IssuesState IssuesState
        {
            get => _issuesState;
            private set
            {
                if (_issuesState == value)
                {
                    return;
                }

                _issuesState = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasIssues));
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(IsFilteredEmpty));
                OnPropertyChanged(nameof(HasStaleElement));
            }
        }

        public string StateMessage
        {
            get => _stateMessage;
            private set
            {
                if (_stateMessage == value)
                {
                    return;
                }

                _stateMessage = value;
                OnPropertyChanged();
            }
        }

        public bool HasIssues => IssuesState == IssuesState.Loaded || IssuesState == IssuesState.StaleElement;

        public bool IsEmpty => IssuesState == IssuesState.Empty;

        public bool IsFilteredEmpty => IssuesState == IssuesState.FilteredEmpty;

        public bool HasStaleElement => Issues.Any(issue => issue.IsStale);

        public bool HasSelection => SelectedIssue != null;

        public int VisibleIssueCount => FilteredIssues.Cast<object>().Count();

        public int TotalIssueCount => Issues.Count;

        public void SetProjectContext(string? projectGuid)
        {
            _projectGuid = string.IsNullOrWhiteSpace(projectGuid) ? "local-project" : projectGuid!;
        }

        public void SetIssues(IEnumerable<QaIssue> issues)
        {
            Issues.Clear();

            var materializedIssues = (issues ?? Enumerable.Empty<QaIssue>()).ToList();
            TryApplySavedState(materializedIssues);

            foreach (var issue in materializedIssues)
            {
                Issues.Add(new QaIssueViewModel(issue));
            }

            RebuildFilterOptions();
            RefreshFilters();
            SelectedIssue = FilteredIssues.Cast<QaIssueViewModel>().FirstOrDefault();
        }

        public void HandleRevitResponse(RevitRequestResponse response)
        {
            if (response == null)
            {
                return;
            }

            if (response.RequestName == "ApplyFix")
            {
                StateMessage = response.Message;
                if (response.Success)
                {
                    foreach (var selectedIssue in Issues.Where(item => item.IsSelected))
                    {
                        selectedIssue.SelectedStatus = IssueStatus.Resolved;
                        PersistIssueState(selectedIssue);
                        selectedIssue.IsSelected = false;
                    }

                    RefreshFilters();
                }

                return;
            }

            if (response.RequestName != "SelectElement" && response.RequestName != "ZoomToElement")
            {
                return;
            }

            if (response.Success)
            {
                StateMessage = response.Message;
                return;
            }

            var issue = FindIssueFromPayload(response.Payload) ?? SelectedIssue;
            if (issue != null && response.Message == "This element no longer exists in the model.")
            {
                issue.IsStale = true;
                IssuesState = IssuesState.StaleElement;
            }

            StateMessage = response.Message;
        }

        private bool FilterIssue(object item)
        {
            if (item is not QaIssueViewModel issue)
            {
                return false;
            }

            return MatchesFilter(SelectedSeverity, issue.Severity)
                && MatchesFilter(SelectedStatus, issue.Status)
                && MatchesFilter(SelectedCategory, issue.Category)
                && MatchesFilter(SelectedDiscipline, issue.Discipline)
                && MatchesSearch(issue);
        }

        private void RefreshFilters()
        {
            FilteredIssues.Refresh();
            UpdateStateAfterFilter();
            OnPropertyChanged(nameof(VisibleIssueCount));
            RaiseCommandStates();
        }

        private void UpdateStateAfterFilter()
        {
            if (Issues.Count == 0)
            {
                IssuesState = IssuesState.Empty;
                StateMessage = "No issues found. Run a scan or adjust filters.";
                return;
            }

            if (!FilteredIssues.Cast<object>().Any())
            {
                IssuesState = IssuesState.FilteredEmpty;
                StateMessage = "No issues match the current filters.";
                return;
            }

            IssuesState = Issues.Any(issue => issue.IsStale)
                ? IssuesState.StaleElement
                : IssuesState.Loaded;
            StateMessage = IssuesState == IssuesState.StaleElement
                ? "This element no longer exists in the model."
                : "Issues loaded.";
        }

        private void RebuildFilterOptions()
        {
            ReplaceOptions(CategoryOptions, Issues.Select(issue => issue.Category));
            ReplaceOptions(DisciplineOptions, Issues.Select(issue => issue.Discipline));
            OnPropertyChanged(nameof(TotalIssueCount));
        }

        private static void ReplaceOptions(ObservableCollection<string> target, IEnumerable<string> values)
        {
            target.Clear();
            target.Add(AllFilter);

            foreach (var value in values
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(value => value))
            {
                target.Add(value);
            }
        }

        private static bool MatchesFilter(string selectedValue, string issueValue)
        {
            return string.IsNullOrWhiteSpace(selectedValue)
                || selectedValue == AllFilter
                || string.Equals(selectedValue, issueValue, StringComparison.OrdinalIgnoreCase);
        }

        private bool MatchesSearch(QaIssueViewModel issue)
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                return true;
            }

            var term = SearchText.Trim();
            return Contains(issue.Title, term)
                || Contains(issue.Message, term)
                || Contains(issue.Category, term)
                || Contains(issue.ElementIdText, term)
                || Contains(issue.ParameterName, term)
                || Contains(issue.RuleId, term);
        }

        private static bool Contains(string? value, string term)
        {
            return value?.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool CanNavigate(object parameter)
        {
            var issue = ResolveIssue(parameter);
            return _dispatcher != null && issue != null && issue.ElementId > 0;
        }

        private void QueueNavigation(object parameter, bool selectElement)
        {
            var issue = ResolveIssue(parameter);
            if (issue == null)
            {
                return;
            }

            SelectedIssue = issue;

            if (_dispatcher == null)
            {
                StateMessage = "Open a project before navigating to an issue.";
                return;
            }

            var result = _dispatcher.Enqueue(selectElement
                ? new SelectElementRequest(issue.ElementId)
                : new ZoomToElementRequest(issue.ElementId));

            StateMessage = result.Success
                ? (selectElement ? "Select element request queued." : "Zoom element request queued.")
                : result.Message ?? "Could not navigate to this element.";
        }

        private void CopyElementId(object parameter)
        {
            var issue = ResolveIssue(parameter);
            if (issue == null)
            {
                return;
            }

            try
            {
                Clipboard.SetText(issue.ElementIdText);
                StateMessage = "Element ID copied.";
            }
            catch (Exception)
            {
                StateMessage = "Could not copy the element ID.";
            }
        }

        private void ChangeStatus(object parameter)
        {
            if (SelectedIssue == null)
            {
                return;
            }

            if (parameter is IssueStatus status)
            {
                SelectedIssue.SelectedStatus = status;
            }
            else if (parameter is string statusText && Enum.TryParse<IssueStatus>(statusText, out var parsed))
            {
                SelectedIssue.SelectedStatus = parsed;
            }

            RefreshFilters();
            PersistIssueState(SelectedIssue);
            StateMessage = "Issue status saved.";
        }

        private void AddNote(object parameter)
        {
            if (SelectedIssue == null)
            {
                return;
            }

            SelectedIssue.NoteText = Convert.ToString(parameter, CultureInfo.CurrentCulture) ?? SelectedIssue.NoteText;
            PersistIssueState(SelectedIssue);
            StateMessage = "Issue note saved.";
        }

        private void ClearFilters()
        {
            _selectedSeverity = AllFilter;
            _selectedStatus = AllFilter;
            _selectedCategory = AllFilter;
            _selectedDiscipline = AllFilter;
            _searchText = string.Empty;

            OnPropertyChanged(nameof(SelectedSeverity));
            OnPropertyChanged(nameof(SelectedStatus));
            OnPropertyChanged(nameof(SelectedCategory));
            OnPropertyChanged(nameof(SelectedDiscipline));
            OnPropertyChanged(nameof(SearchText));
            RefreshFilters();
        }

        private void SelectAllVisibleIssues()
        {
            foreach (var issue in FilteredIssues.Cast<QaIssueViewModel>())
            {
                issue.IsSelected = true;
            }

            RaiseCommandStates();
        }

        private void ApplyAutoFix()
        {
            var previews = BuildFixPreviews().ToList();
            if (previews.Count == 0)
            {
                StateMessage = "No selected issues have a safe auto-fix preview. Review fix suggestions or update values manually.";
                return;
            }

            var dialog = new FixPreviewDialog(previews)
            {
                Owner = Application.Current?.Windows.OfType<Window>().FirstOrDefault(window => window.IsActive)
            };

            if (dialog.ShowDialog() != true)
            {
                StateMessage = "Auto-fix cancelled.";
                return;
            }

            if (_dispatcher == null)
            {
                StateMessage = "Open a project before applying auto-fix.";
                return;
            }

            var enqueueResult = _dispatcher.Enqueue(new ApplyFixRequest(previews));
            StateMessage = enqueueResult.Success
                ? "Auto-fix request queued."
                : enqueueResult.Message ?? "Could not queue auto-fix request.";
        }

        private IEnumerable<FixPreview> BuildFixPreviews()
        {
            foreach (var issue in Issues.Where(issue => issue.IsSelected && !issue.IsStale))
            {
                var newValue = InferDefaultValue(issue.FixSuggestion);
                if (newValue == null || string.IsNullOrWhiteSpace(issue.ParameterName))
                {
                    continue;
                }

                yield return new FixPreview
                {
                    IssueId = issue.Id,
                    RuleId = issue.RuleId,
                    Fingerprint = issue.Fingerprint,
                    ElementId = issue.ElementId,
                    UniqueId = issue.UniqueId,
                    IssueTitle = issue.Title,
                    ParameterName = issue.ParameterName,
                    OldValue = "(current model value)",
                    NewValue = newValue,
                    FixDescription = "Apply default value from issue fix suggestion."
                };
            }
        }

        private static string? InferDefaultValue(string? fixSuggestion)
        {
            if (string.IsNullOrWhiteSpace(fixSuggestion))
            {
                return null;
            }

            var text = fixSuggestion!;
            if (text.IndexOf("N/A", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "N/A";
            }

            if (text.IndexOf("PENDING_REVIEW", StringComparison.OrdinalIgnoreCase) >= 0 ||
                text.IndexOf("pending", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "PENDING_REVIEW";
            }

            if (text.IndexOf("default", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "PENDING_REVIEW";
            }

            return null;
        }

        private QaIssueViewModel? ResolveIssue(object parameter)
        {
            return parameter as QaIssueViewModel ?? SelectedIssue;
        }

        private void TryApplySavedState(IReadOnlyList<QaIssue> issues)
        {
            try
            {
                _issueStatePersistenceService.ApplySavedState(_projectGuid, issues);
            }
            catch (Exception exception) when (exception is InvalidOperationException || exception is System.IO.IOException || exception is UnauthorizedAccessException)
            {
                StateMessage = "Issues loaded, but saved status and notes could not be restored.";
            }
        }

        private void PersistIssueState(QaIssueViewModel issue)
        {
            if (!_shouldAutoSaveIssueState())
            {
                return;
            }

            try
            {
                _issueStatePersistenceService.SaveIssueState(
                    _projectGuid,
                    issue.Fingerprint,
                    issue.SelectedStatus,
                    issue.NoteText);
            }
            catch (Exception exception) when (exception is ArgumentException || exception is InvalidOperationException || exception is System.IO.IOException || exception is UnauthorizedAccessException)
            {
                StateMessage = "Issue state changed, but could not be persisted.";
            }
        }

        private QaIssueViewModel? FindIssueFromPayload(object? payload)
        {
            if (payload == null)
            {
                return null;
            }

            if (!long.TryParse(Convert.ToString(payload, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var elementId))
            {
                return null;
            }

            return Issues.FirstOrDefault(issue => issue.ElementId == elementId);
        }

        private void RaiseCommandStates()
        {
            foreach (var command in new[]
            {
                SelectElementCommand,
                ZoomToElementCommand,
                CopyElementIdCommand,
                ChangeStatusCommand,
                AddNoteCommand,
                SelectAllCommand,
                ApplyAutoFixCommand,
                ExportSelectionCommand
            }.OfType<RelayCommand>())
            {
                command.RaiseCanExecuteChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public sealed class QaIssueViewModel : INotifyPropertyChanged
    {
        private IssueStatus _selectedStatus;
        private string _noteText = string.Empty;
        private bool _isSelected;
        private bool _isStale;

        public QaIssueViewModel(QaIssue issue)
        {
            Id = issue.Id;
            Fingerprint = issue.Fingerprint;
            RuleId = issue.RuleId;
            Severity = issue.Severity.ToString();
            _selectedStatus = issue.Status;
            ElementId = issue.ElementId;
            ElementIdText = issue.ElementId.ToString(CultureInfo.InvariantCulture);
            UniqueId = issue.UniqueId;
            Category = issue.Category;
            Family = issue.Family;
            Type = issue.Type;
            Level = "-";
            Workset = "-";
            ParameterName = issue.ParameterName;
            Title = issue.Title;
            Message = issue.Message;
            FixSuggestion = issue.FixSuggestion ?? "Review the model element and update the required data.";
            _noteText = issue.Note ?? string.Empty;
            Discipline = issue.AssignedDiscipline.ToString();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Id { get; }

        public string Fingerprint { get; }

        public string RuleId { get; }

        public string Severity { get; }

        public IssueStatus SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (_selectedStatus == value)
                {
                    return;
                }

                _selectedStatus = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Status));
            }
        }

        public string Status => SelectedStatus.ToString();

        public long ElementId { get; }

        public string ElementIdText { get; }

        public string UniqueId { get; }

        public string Category { get; }

        public string Family { get; }

        public string Type { get; }

        public string Level { get; }

        public string Workset { get; }

        public string ParameterName { get; }

        public string Title { get; }

        public string Message { get; }

        public string FixSuggestion { get; }

        public string Discipline { get; }

        public string NoteText
        {
            get => _noteText;
            set
            {
                if (_noteText == value)
                {
                    return;
                }

                _noteText = value ?? string.Empty;
                OnPropertyChanged();
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected == value)
                {
                    return;
                }

                _isSelected = value;
                OnPropertyChanged();
            }
        }

        public bool IsStale
        {
            get => _isStale;
            set
            {
                if (_isStale == value)
                {
                    return;
                }

                _isStale = value;
                OnPropertyChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
