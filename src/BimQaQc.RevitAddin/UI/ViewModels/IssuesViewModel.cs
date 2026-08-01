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
        private enum NavigationAction
        {
            Select,
            Zoom,
            Isolate
        }

        private const string AllFilter = "All";
        private const string NeedsActionFilter = "Errors & Warnings";
        private readonly RevitRequestDispatcher? _dispatcher;
        private readonly IssueStatePersistenceService _issueStatePersistenceService;
        private readonly Func<bool> _shouldAutoSaveIssueState;
        private string _projectGuid = "local-project";
        private string _selectedSeverity = AllFilter;
        private string _selectedStatus = AllFilter;
        private string _selectedCategory = AllFilter;
        private string _selectedDiscipline = AllFilter;
        private string _searchText = string.Empty;
        private bool _onlyFixable;
        private QaIssueViewModel? _selectedIssue;
        private IssueGroupViewModel? _selectedIssueGroup;
        private IssuesState _issuesState = IssuesState.Empty;
        private string _stateMessage = "No issues found. Run a scan or adjust filters.";
        private bool _hasInitializedSeverityExpansion;

        public IssuesViewModel(
            RevitRequestDispatcher? dispatcher = null,
            IssueStatePersistenceService? issueStatePersistenceService = null,
            Func<bool>? shouldAutoSaveIssueState = null)
        {
            _dispatcher = dispatcher;
            _issueStatePersistenceService = issueStatePersistenceService ?? new IssueStatePersistenceService();
            _shouldAutoSaveIssueState = shouldAutoSaveIssueState ?? (() => true);
            Issues = new ObservableCollection<QaIssueViewModel>();
            IssueGroups = new ObservableCollection<IssueGroupSummary>();
            IssueSeveritySections = new ObservableCollection<IssueSeveritySectionViewModel>(CreateSeveritySections());
            FilteredIssues = CollectionViewSource.GetDefaultView(Issues);
            FilteredIssues.Filter = FilterIssue;

            SeverityOptions = new ObservableCollection<string>(new[] { AllFilter, "Error", "Warning", "Info" });
            StatusOptions = new ObservableCollection<string>(
                new[] { AllFilter }.Concat(Enum.GetNames(typeof(IssueStatus))));
            CategoryOptions = new ObservableCollection<string>(new[] { AllFilter });
            DisciplineOptions = new ObservableCollection<string>(new[] { AllFilter });

            SelectElementCommand = new RelayCommand(parameter => QueueNavigation(parameter, NavigationAction.Select), CanNavigate);
            ZoomToElementCommand = new RelayCommand(parameter => QueueNavigation(parameter, NavigationAction.Zoom), CanNavigate);
            IsolateElementCommand = new RelayCommand(parameter => QueueNavigation(parameter, NavigationAction.Isolate), CanNavigate);
            CopyElementIdCommand = new RelayCommand(CopyElementId, parameter => ResolveIssue(parameter) != null);
            ChangeStatusCommand = new RelayCommand(ChangeStatus, _ => SelectedIssue != null);
            AddNoteCommand = new RelayCommand(AddNote, _ => SelectedIssue != null);
            ClearFiltersCommand = new RelayCommand(_ => ClearFilters());
            ShowInfoCommand = new RelayCommand(_ => SelectedSeverity = "Info");
            ToggleSeveritySectionCommand = new RelayCommand(ToggleSeveritySection);
            SelectIssueGroupCommand = new RelayCommand(SelectIssueGroup, parameter => parameter is IssueGroupViewModel);
            ToggleIssueGroupCommand = new RelayCommand(ToggleIssueGroup, parameter => parameter is IssueGroupViewModel);
            SelectIssueCommand = new RelayCommand(SelectIssue, parameter => parameter is QaIssueViewModel);
            CollapseAllCommand = new RelayCommand(_ => CollapseAllSections());
            SelectAllCommand = new RelayCommand(_ => SelectAllVisibleIssues(), _ => FilteredIssues.Cast<object>().Any());
            ApplyAutoFixCommand = new RelayCommand(_ => ApplyAutoFix(), _ => Issues.Any(issue => issue.IsSelected) || SelectedIssue != null);
            ExportSelectionCommand = new RelayCommand(_ => StateMessage = "Export selection is planned for the report phase.", _ => Issues.Any(issue => issue.IsSelected));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public ObservableCollection<QaIssueViewModel> Issues { get; }

        public ObservableCollection<IssueGroupSummary> IssueGroups { get; }

        public ObservableCollection<IssueSeveritySectionViewModel> IssueSeveritySections { get; }

        public ICollectionView FilteredIssues { get; }

        public ObservableCollection<string> SeverityOptions { get; }

        public ObservableCollection<string> StatusOptions { get; }

        public ObservableCollection<string> CategoryOptions { get; }

        public ObservableCollection<string> DisciplineOptions { get; }

        public ICommand SelectElementCommand { get; }

        public ICommand ZoomToElementCommand { get; }

        public ICommand IsolateElementCommand { get; }

        public ICommand CopyElementIdCommand { get; }

        public ICommand ChangeStatusCommand { get; }

        public ICommand AddNoteCommand { get; }

        public ICommand ClearFiltersCommand { get; }

        public ICommand ShowInfoCommand { get; }

        public ICommand ToggleSeveritySectionCommand { get; }

        public ICommand SelectIssueGroupCommand { get; }

        public ICommand ToggleIssueGroupCommand { get; }

        public ICommand SelectIssueCommand { get; }

        public ICommand CollapseAllCommand { get; }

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
                SelectedIssueGroup = null;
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
                OnPropertyChanged(nameof(SearchPlaceholderVisibility));
            }
        }

        public Visibility SearchPlaceholderVisibility => string.IsNullOrWhiteSpace(SearchText)
            ? Visibility.Visible
            : Visibility.Collapsed;

        public bool OnlyFixable
        {
            get => _onlyFixable;
            set
            {
                if (_onlyFixable == value)
                {
                    return;
                }

                _onlyFixable = value;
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
                OnPropertyChanged(nameof(FooterStatusText));
                RaiseCommandStates();
            }
        }

        public IssueGroupViewModel? SelectedIssueGroup
        {
            get => _selectedIssueGroup;
            private set
            {
                if (_selectedIssueGroup == value)
                {
                    return;
                }

                if (_selectedIssueGroup != null)
                {
                    _selectedIssueGroup.IsSelected = false;
                }

                _selectedIssueGroup = value;

                if (_selectedIssueGroup != null)
                {
                    _selectedIssueGroup.IsSelected = true;
                }

                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelectedIssueGroup));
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

        public bool HasSelectedIssueGroup => SelectedIssueGroup != null;

        public int VisibleIssueCount => FilteredIssues.Cast<object>().Count();

        public int TotalIssueCount => Issues.Count;

        public bool HasIssueGroups => IssueGroups.Count > 0;

        public string FooterStatusText => TotalIssueCount.ToString(CultureInfo.InvariantCulture) +
                                          " Issues Found | " +
                                          Issues.Count(issue => issue.IsSelected).ToString(CultureInfo.InvariantCulture) +
                                          " Selected";

        public void SetProjectContext(string? projectGuid)
        {
            _projectGuid = string.IsNullOrWhiteSpace(projectGuid) ? "local-project" : projectGuid!;
        }

        public void SetIssues(IEnumerable<QaIssue> issues)
        {
            Issues.Clear();
            SelectedIssueGroup = null;
            _hasInitializedSeverityExpansion = false;

            var materializedIssues = (issues ?? Enumerable.Empty<QaIssue>()).ToList();
            TryApplySavedState(materializedIssues);

            foreach (var issue in materializedIssues)
            {
                Issues.Add(new QaIssueViewModel(issue));
            }

            RebuildFilterOptions();
            RefreshFilters();
            SelectIssue(FilteredIssues.Cast<QaIssueViewModel>().FirstOrDefault());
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

            if (response.RequestName != "SelectElement" &&
                response.RequestName != "ZoomToElement" &&
                response.RequestName != "IsolateElement")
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

            return MatchesBaseFilter(issue)
                && (SelectedIssueGroup != null
                    ? MatchesSelectedGroup(issue)
                    : MatchesFilter(SelectedSeverity, issue.Severity));
        }

        private void RefreshFilters()
        {
            RebuildIssueSections();
            FilteredIssues.Refresh();
            UpdateStateAfterFilter();
            OnPropertyChanged(nameof(VisibleIssueCount));
            OnPropertyChanged(nameof(HasIssueGroups));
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
                StateMessage = SelectedIssueGroup != null
                    ? "No elements match the selected issue group and filters."
                    : "No issues match the current filters.";
                return;
            }

            IssuesState = Issues.Any(issue => issue.IsStale)
                ? IssuesState.StaleElement
                : IssuesState.Loaded;
            StateMessage = IssuesState == IssuesState.StaleElement
                ? "This element no longer exists in the model."
                : SelectedIssueGroup != null
                    ? "Showing " + SelectedIssueGroup.CountText + " for " + SelectedIssueGroup.Title + "."
                : "Issues loaded.";
        }

        private void RebuildFilterOptions()
        {
            ReplaceOptions(CategoryOptions, Issues.Select(issue => issue.Category));
            ReplaceOptions(DisciplineOptions, Issues.Select(issue => issue.Discipline));
            OnPropertyChanged(nameof(TotalIssueCount));
            OnPropertyChanged(nameof(FooterStatusText));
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
            if (selectedValue == NeedsActionFilter)
            {
                return string.Equals(issueValue, "Error", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(issueValue, "Warning", StringComparison.OrdinalIgnoreCase);
            }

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

        private bool MatchesBaseFilter(QaIssueViewModel issue)
        {
            return MatchesFilter(SelectedStatus, issue.Status)
                && MatchesFilter(SelectedCategory, issue.Category)
                && MatchesFilter(SelectedDiscipline, issue.Discipline)
                && (!OnlyFixable || issue.HasExplicitFixSuggestion)
                && MatchesSearch(issue);
        }

        private bool MatchesSelectedGroup(QaIssueViewModel issue)
        {
            return SelectedIssueGroup != null &&
                string.Equals(
                    IssueGroupingService.BuildGroupKey(issue.ToIssue()),
                    SelectedIssueGroup.Key,
                    StringComparison.OrdinalIgnoreCase);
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

        private void QueueNavigation(object parameter, NavigationAction action)
        {
            var issue = ResolveIssue(parameter);
            if (issue == null)
            {
                return;
            }

            SelectIssue(issue);

            if (_dispatcher == null)
            {
                StateMessage = "Open a project before navigating to an issue.";
                return;
            }

            var request = action == NavigationAction.Select
                ? (IRevitRequest)new SelectElementRequest(issue.ElementId)
                : action == NavigationAction.Zoom
                    ? new ZoomToElementRequest(issue.ElementId)
                    : new IsolateElementRequest(issue.ElementId);

            var result = _dispatcher.Enqueue(request);
            StateMessage = result.Success
                ? BuildNavigationQueuedMessage(action)
                : result.Message ?? "Could not navigate to this element.";
        }

        private static string BuildNavigationQueuedMessage(NavigationAction action)
        {
            return action == NavigationAction.Select
                ? "Select element request queued."
                : action == NavigationAction.Zoom
                    ? "Zoom element request queued."
                    : "Isolate element request queued.";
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
            SelectedIssueGroup = null;
            _selectedSeverity = AllFilter;
            _selectedStatus = AllFilter;
            _selectedCategory = AllFilter;
            _selectedDiscipline = AllFilter;
            _searchText = string.Empty;
            _onlyFixable = false;

            OnPropertyChanged(nameof(SelectedSeverity));
            OnPropertyChanged(nameof(SelectedStatus));
            OnPropertyChanged(nameof(SelectedCategory));
            OnPropertyChanged(nameof(SelectedDiscipline));
            OnPropertyChanged(nameof(SearchText));
            OnPropertyChanged(nameof(SearchPlaceholderVisibility));
            OnPropertyChanged(nameof(OnlyFixable));
            RefreshFilters();
        }

        private void ToggleSeveritySection(object parameter)
        {
            if (parameter is IssueSeveritySectionViewModel section)
            {
                section.IsExpanded = !section.IsExpanded;
            }
        }

        private void SelectIssueGroup(object parameter)
        {
            if (parameter is not IssueGroupViewModel group)
            {
                return;
            }

            SelectedIssueGroup = SelectedIssueGroup?.Key == group.Key ? null : group;
            FilteredIssues.Refresh();
            SelectedIssue = FilteredIssues.Cast<QaIssueViewModel>().FirstOrDefault();
            UpdateStateAfterFilter();
            OnPropertyChanged(nameof(VisibleIssueCount));
            RaiseCommandStates();
        }

        private void ToggleIssueGroup(object parameter)
        {
            if (parameter is not IssueGroupViewModel group)
            {
                return;
            }

            group.IsExpanded = !group.IsExpanded;
            SelectedIssueGroup = group;
            SelectIssue(group.Elements.FirstOrDefault());
            FilteredIssues.Refresh();
            UpdateStateAfterFilter();
            OnPropertyChanged(nameof(VisibleIssueCount));
            RaiseCommandStates();
        }

        private void SelectIssue(object parameter)
        {
            if (parameter is not QaIssueViewModel issue)
            {
                return;
            }

            foreach (var existingIssue in Issues)
            {
                existingIssue.IsSelected = false;
            }

            issue.IsSelected = true;
            SelectedIssue = issue;
            OnPropertyChanged(nameof(FooterStatusText));
            RaiseCommandStates();
        }

        private void CollapseAllSections()
        {
            foreach (var section in IssueSeveritySections)
            {
                section.IsExpanded = false;
                foreach (var group in section.Groups)
                {
                    group.IsExpanded = false;
                }
            }
        }

        private void SelectAllVisibleIssues()
        {
            foreach (var issue in FilteredIssues.Cast<QaIssueViewModel>())
            {
                issue.IsSelected = true;
            }

            OnPropertyChanged(nameof(FooterStatusText));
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
            var selectedIssues = Issues
                .Where(issue => issue.IsSelected && !issue.IsStale)
                .DefaultIfEmpty(SelectedIssue)
                .Where(issue => issue != null && !issue.IsStale)
                .Cast<QaIssueViewModel>();

            foreach (var issue in selectedIssues)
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

        private void RebuildIssueSections()
        {
            var selectedGroupKey = SelectedIssueGroup?.Key;
            var expandedGroupKeys = new HashSet<string>(
                IssueSeveritySections
                    .SelectMany(section => section.Groups)
                    .Where(group => group.IsExpanded)
                    .Select(group => group.Key),
                StringComparer.OrdinalIgnoreCase);
            var baseIssues = Issues.Where(MatchesBaseFilter).ToList();
            var summaries = IssueGroupingService.Group(baseIssues.Select(issue => issue.ToIssue()));
            var selectedGroup = default(IssueGroupViewModel);

            IssueGroups.Clear();
            foreach (var summary in summaries)
            {
                IssueGroups.Add(summary);
            }

            foreach (var section in IssueSeveritySections)
            {
                var sectionGroups = summaries
                    .Where(summary => string.Equals(summary.Severity.ToString(), section.Severity, StringComparison.OrdinalIgnoreCase))
                    .Select(summary =>
                    {
                        var elements = baseIssues
                            .Where(issue => string.Equals(IssueGroupingService.BuildGroupKey(issue.ToIssue()), summary.Key, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(issue => issue.ElementId)
                            .ToList();
                        var group = new IssueGroupViewModel(summary, elements);
                        group.IsSelected = string.Equals(group.Key, selectedGroupKey, StringComparison.OrdinalIgnoreCase);
                        group.IsExpanded = group.IsSelected || expandedGroupKeys.Contains(group.Key);
                        if (group.IsSelected)
                        {
                            selectedGroup = group;
                        }

                        return group;
                    })
                    .ToList();

                var count = baseIssues.Count(issue => string.Equals(issue.Severity, section.Severity, StringComparison.OrdinalIgnoreCase));
                section.ReplaceGroups(sectionGroups, count);
            }

            if (!_hasInitializedSeverityExpansion)
            {
                ExpandFirstNonEmptySection();
                _hasInitializedSeverityExpansion = true;
            }

            if (selectedGroupKey != null && selectedGroup == null)
            {
                SelectedIssueGroup = null;
            }
            else if (selectedGroup != null && !ReferenceEquals(SelectedIssueGroup, selectedGroup))
            {
                _selectedIssueGroup = selectedGroup;
                OnPropertyChanged(nameof(SelectedIssueGroup));
                OnPropertyChanged(nameof(HasSelectedIssueGroup));
            }
        }

        private void ExpandFirstNonEmptySection()
        {
            var expanded = false;
            foreach (var section in IssueSeveritySections)
            {
                section.IsExpanded = !expanded && section.Count > 0;
                if (section.IsExpanded)
                {
                    var firstGroup = section.Groups.FirstOrDefault();
                    if (firstGroup != null && !section.Groups.Any(group => group.IsExpanded))
                    {
                        firstGroup.IsExpanded = true;
                        SelectedIssueGroup = firstGroup;
                        SelectIssue(firstGroup.Elements.FirstOrDefault());
                    }
                }

                expanded = expanded || section.IsExpanded;
            }
        }

        private static IEnumerable<IssueSeveritySectionViewModel> CreateSeveritySections()
        {
            yield return new IssueSeveritySectionViewModel("Errors", "Error", "#DC2626", "#FCA5A5", "#FEF2F2", "#991B1B", "!");
            yield return new IssueSeveritySectionViewModel("Warnings", "Warning", "#D97706", "#FCD34D", "#FFFBEB", "#B45309", "!");
            yield return new IssueSeveritySectionViewModel("Info", "Info", "#2563EB", "#93C5FD", "#EFF6FF", "#1D4ED8", "i");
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
                IsolateElementCommand,
                SelectIssueCommand,
                ToggleIssueGroupCommand,
                CollapseAllCommand,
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

    public sealed class IssueSeveritySectionViewModel : INotifyPropertyChanged
    {
        private bool _isExpanded;
        private int _count;

        public IssueSeveritySectionViewModel(
            string title,
            string severity,
            string accentBrush,
            string borderBrush,
            string headerBackground,
            string titleBrush,
            string iconGlyph)
        {
            Title = title;
            Severity = severity;
            AccentBrush = accentBrush;
            BorderBrush = borderBrush;
            HeaderBackground = headerBackground;
            TitleBrush = titleBrush;
            IconGlyph = iconGlyph;
            Groups = new ObservableCollection<IssueGroupViewModel>();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Title { get; }

        public string Severity { get; }

        public string AccentBrush { get; }

        public string BorderBrush { get; }

        public string HeaderBackground { get; }

        public string TitleBrush { get; }

        public string IconGlyph { get; }

        public ObservableCollection<IssueGroupViewModel> Groups { get; }

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ExpandGlyph));
            }
        }

        public int Count
        {
            get => _count;
            private set
            {
                if (_count == value)
                {
                    return;
                }

                _count = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CountText));
            }
        }

        public string CountText => Count.ToString(CultureInfo.InvariantCulture) + (Count == 1 ? " issue" : " issues");

        public string GroupCountText => Groups.Count.ToString(CultureInfo.InvariantCulture) + (Groups.Count == 1 ? " group" : " groups");

        public string ExpandGlyph => IsExpanded ? "\uE70D" : "\uE76C";

        public bool HasGroups => Groups.Count > 0;

        public void ReplaceGroups(IEnumerable<IssueGroupViewModel> groups, int count)
        {
            Count = Math.Max(0, count);
            Groups.Clear();

            foreach (var group in groups)
            {
                Groups.Add(group);
            }

            OnPropertyChanged(nameof(GroupCountText));
            OnPropertyChanged(nameof(HasGroups));
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public sealed class IssueGroupViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;
        private bool _isExpanded;

        public IssueGroupViewModel(IssueGroupSummary summary, IEnumerable<QaIssueViewModel> elements)
        {
            Key = summary.Key;
            RuleId = summary.RuleId;
            Title = summary.Title;
            Severity = summary.Severity.ToString();
            Category = summary.Category;
            ParameterName = summary.ParameterName;
            Status = summary.Status.ToString();
            Discipline = summary.Discipline.ToString();
            Count = summary.Count;
            CountText = summary.CountText;
            DetailText = summary.DetailText;
            SampleElementText = summary.SampleElementIds.Count == 0
                ? "No selectable element samples"
                : "Sample elements: " + string.Join(", ", summary.SampleElementIds.Select(id => id.ToString(CultureInfo.InvariantCulture)));
            Elements = new ObservableCollection<QaIssueViewModel>(elements ?? Enumerable.Empty<QaIssueViewModel>());
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Key { get; }

        public string RuleId { get; }

        public string Title { get; }

        public string Severity { get; }

        public string Category { get; }

        public string ParameterName { get; }

        public string Status { get; }

        public string Discipline { get; }

        public int Count { get; }

        public string CountText { get; }

        public string DetailText { get; }

        public string SampleElementText { get; }

        public ObservableCollection<QaIssueViewModel> Elements { get; }

        public string ElementCountText => CountText;

        public string ExpandGlyph => IsExpanded ? "\uE70D" : "\uE76C";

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

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ExpandGlyph));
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
            HasExplicitFixSuggestion = !string.IsNullOrWhiteSpace(issue.FixSuggestion);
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

        public bool HasExplicitFixSuggestion { get; }

        public QaIssue ToIssue()
        {
            Enum.TryParse<IssueSeverity>(Severity, out var severity);
            Enum.TryParse<IssueDiscipline>(Discipline, out var discipline);

            return new QaIssue
            {
                Id = Id,
                Fingerprint = Fingerprint,
                RuleId = RuleId,
                Severity = severity,
                Status = SelectedStatus,
                ElementId = ElementId,
                UniqueId = UniqueId,
                Category = Category,
                Family = Family,
                Type = Type,
                ParameterName = ParameterName,
                Title = Title,
                Message = Message,
                FixSuggestion = FixSuggestion,
                Note = NoteText,
                AssignedDiscipline = discipline
            };
        }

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
