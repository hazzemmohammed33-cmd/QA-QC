using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class RunScanViewModel : INotifyPropertyChanged
    {
        private readonly Action? _viewResults;
        private readonly DispatcherTimer _progressAnimationTimer;
        private double _animatedProgressPercentage;
        private bool _scanAnimationWasRunning;

        public RunScanViewModel(DashboardViewModel dashboard, Action? viewResults = null)
        {
            Dashboard = dashboard ?? throw new ArgumentNullException(nameof(dashboard));
            _viewResults = viewResults;
            _progressAnimationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(120)
            };
            _progressAnimationTimer.Tick += (_, _) => AdvanceProgressAnimation();
            ScopeOptions = new ObservableCollection<ScanScopeOptionViewModel>
            {
                new ScanScopeOptionViewModel("Whole Model", ScanScope.WholeModel),
                new ScanScopeOptionViewModel("Target Categories", ScanScope.SelectedCategories),
                new ScanScopeOptionViewModel("Selected Elements", ScanScope.CurrentSelection)
            };
            DisciplineOptions = new ObservableCollection<RunScanOptionViewModel>
            {
                new RunScanOptionViewModel("Architecture", true),
                new RunScanOptionViewModel("Structure", true),
                new RunScanOptionViewModel("Mechanical", false),
                new RunScanOptionViewModel("Electrical", false)
            };
            TargetCategories = new ObservableCollection<ScanTargetCategoryViewModel>();

            Dashboard.PropertyChanged += OnDashboardPropertyChanged;
            RebuildTargetCategoriesForProfile(selectAll: true);
            SelectedScopeOption = ScopeOptions.First(option => option.Scope == Dashboard.SelectedScope);
            SelectScopeCommand = new RelayCommand(SelectScope, _ => !Dashboard.IsScanning);
            ToggleAllCategoriesCommand = new RelayCommand(_ => ToggleAllCategories());
            ViewResultsCommand = new RelayCommand(_ => _viewResults?.Invoke(), _ => Dashboard.HasResults);
            UpdateScopeSelection();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public DashboardViewModel Dashboard { get; }

        public ObservableCollection<QaProfile> Profiles => Dashboard.Profiles;

        public ObservableCollection<ScanScopeOptionViewModel> ScopeOptions { get; }

        public ObservableCollection<RunScanOptionViewModel> DisciplineOptions { get; }

        public ObservableCollection<ScanTargetCategoryViewModel> TargetCategories { get; }

        public ICommand RunScanCommand => Dashboard.RunScanCommand;

        public ICommand CancelScanCommand => Dashboard.CancelScanCommand;

        public ICommand SelectScopeCommand { get; }

        public ICommand ToggleAllCategoriesCommand { get; }

        public ICommand ViewResultsCommand { get; }

        public QaProfile SelectedProfile
        {
            get => Dashboard.SelectedProfile;
            set
            {
                if (value == null || ReferenceEquals(Dashboard.SelectedProfile, value))
                {
                    return;
                }

                Dashboard.SelectedProfile = value;
                OnPropertyChanged();
            }
        }

        public ScanScopeOptionViewModel? SelectedScopeOption
        {
            get => ScopeOptions.FirstOrDefault(option => option.Scope == Dashboard.SelectedScope);
            set
            {
                if (value == null || Dashboard.SelectedScope == value.Scope)
                {
                    return;
                }

                Dashboard.SelectedScope = value.Scope;
                OnPropertyChanged();
            }
        }

        public string StatusText => Dashboard.StatusText;

        public bool IsScanning => Dashboard.IsScanning;

        public bool HasError => Dashboard.HasError;

        public string? ErrorMessage => Dashboard.ErrorMessage;

        public double ProgressPercentage => Dashboard.ProgressPercentage;

        public string ProgressPercentageText => Dashboard.ProgressPercentage.ToString("0", CultureInfo.InvariantCulture) + "%";

        public double DisplayedProgressPercentage
        {
            get
            {
                if (Dashboard.HasResults && !Dashboard.IsScanning)
                {
                    return 100;
                }

                if (!Dashboard.IsScanning)
                {
                    return Dashboard.ProgressPercentage;
                }

                return Math.Max(Dashboard.ProgressPercentage, _animatedProgressPercentage);
            }
        }

        public string DisplayedProgressPercentageText => DisplayedProgressPercentage.ToString("0", CultureInfo.InvariantCulture) + "%";

        public string ProgressLabel => Dashboard.ProgressLabel;

        public string ElementsProcessedText => Dashboard.ElementsProcessedText;

        public Visibility IdleStateVisibility => !Dashboard.HasResults && !Dashboard.HasError
            ? Visibility.Visible
            : Visibility.Collapsed;

        public Visibility ActiveStateVisibility => Dashboard.IsScanning
            ? Visibility.Visible
            : Visibility.Collapsed;

        public Visibility CompletedStateVisibility => Dashboard.HasResults && !Dashboard.IsScanning && !Dashboard.HasError
            ? Visibility.Visible
            : Visibility.Collapsed;

        public Visibility ErrorStateVisibility => Dashboard.HasError
            ? Visibility.Visible
            : Visibility.Collapsed;

        public string ExecutionStageTitle
        {
            get
            {
                if (Dashboard.IsScanning)
                {
                    return "Scanning Model";
                }

                if (Dashboard.HasError)
                {
                    return "Scan Failed";
                }

                return Dashboard.HasResults ? "Scan Completed" : "Ready to Scan";
            }
        }

        public string ExecutionStageSubtitle
        {
            get
            {
                if (Dashboard.IsScanning)
                {
                    return "Collecting elements and validating QA rules.";
                }

                if (Dashboard.HasError)
                {
                    return ErrorMessage ?? "The scan could not finish.";
                }

                return Dashboard.HasResults
                    ? "Results are ready on the dashboard."
                    : "Waiting for the next scan.";
            }
        }

        public string CompletedSummaryText => Dashboard.CurrentIssueCount.ToString("n0", CultureInfo.InvariantCulture) + " issues found";

        public string CompletedProfileText => SelectedProfile.Name + " scan completed.";

        public string CategorySelectionToggleText => TargetCategories.Count > 0 && TargetCategories.All(category => category.IsSelected)
            ? "Deselect All"
            : "Select All";

        private void SyncSelectedCategories()
        {
            Dashboard.SelectedCategories.Clear();
            foreach (var category in TargetCategories.Where(category => category.IsSelected))
            {
                Dashboard.SelectedCategories.Add(category.Name);
            }

            OnPropertyChanged(nameof(CategorySelectionToggleText));
        }

        private void ToggleAllCategories()
        {
            var selectAll = TargetCategories.Any(category => !category.IsSelected);
            foreach (var category in TargetCategories)
            {
                category.IsSelected = selectAll;
            }

            SyncSelectedCategories();
        }

        private void SelectScope(object parameter)
        {
            ScanScope? scope = null;
            if (parameter is ScanScopeOptionViewModel option)
            {
                scope = option.Scope;
            }
            else if (parameter is ScanScope directScope)
            {
                scope = directScope;
            }

            if (!scope.HasValue)
            {
                return;
            }

            Dashboard.SelectedScope = scope.Value;
            UpdateScopeSelection();
        }

        private void UpdateScopeSelection()
        {
            foreach (var option in ScopeOptions)
            {
                option.IsSelected = option.Scope == Dashboard.SelectedScope;
            }

            OnPropertyChanged(nameof(SelectedScopeOption));
        }

        private void RebuildTargetCategoriesForProfile(bool selectAll)
        {
            foreach (var category in TargetCategories)
            {
                category.PropertyChanged -= OnTargetCategoryChanged;
            }

            var previouslySelected = TargetCategories
                .Where(category => category.IsSelected)
                .Select(category => category.Name)
                .ToList();
            var previouslySelectedSet = new HashSet<string>(previouslySelected, StringComparer.OrdinalIgnoreCase);

            TargetCategories.Clear();
            foreach (var categoryName in GetProfileTargetCategories(SelectedProfile))
            {
                var isSelected = selectAll || previouslySelectedSet.Count == 0 || previouslySelectedSet.Contains(categoryName);
                var category = new ScanTargetCategoryViewModel(categoryName, 0, isSelected);
                category.PropertyChanged += OnTargetCategoryChanged;
                TargetCategories.Add(category);
            }

            if (TargetCategories.Count > 0 && !TargetCategories.Any(category => category.IsSelected))
            {
                foreach (var category in TargetCategories)
                {
                    category.IsSelected = true;
                }
            }

            SyncSelectedCategories();
            OnPropertyChanged(nameof(CategorySelectionToggleText));
        }

        private static IReadOnlyList<string> GetProfileTargetCategories(QaProfile? profile)
        {
            var categories = profile?.Rules?
                .Where(rule => rule.IsEnabled)
                .Select(rule => rule.CategoryFilter)
                .Where(category => !string.IsNullOrWhiteSpace(category))
                .Select(category => category.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            return categories.Count == 0
                ? new[] { "Model Elements" }
                : categories;
        }

        private void OnTargetCategoryChanged(object? sender, PropertyChangedEventArgs args)
        {
            if (args.PropertyName == nameof(ScanTargetCategoryViewModel.IsSelected))
            {
                SyncSelectedCategories();
            }
        }

        private void OnDashboardPropertyChanged(object? sender, PropertyChangedEventArgs args)
        {
            switch (args.PropertyName)
            {
                case nameof(DashboardViewModel.SelectedProfile):
                    RebuildTargetCategoriesForProfile(selectAll: true);
                    OnPropertyChanged(nameof(SelectedProfile));
                    OnPropertyChanged(nameof(CompletedProfileText));
                    break;
                case nameof(DashboardViewModel.SelectedScope):
                    UpdateScopeSelection();
                    OnPropertyChanged(nameof(SelectedScopeOption));
                    break;
                case nameof(DashboardViewModel.StatusText):
                    OnPropertyChanged(nameof(StatusText));
                    RaiseExecutionStateProperties();
                    break;
                case nameof(DashboardViewModel.IsScanning):
                    OnPropertyChanged(nameof(IsScanning));
                    RaiseExecutionStateProperties();
                    RefreshProgressAnimationState();
                    break;
                case nameof(DashboardViewModel.HasResults):
                    RaiseExecutionStateProperties();
                    RefreshProgressAnimationState();
                    break;
                case nameof(DashboardViewModel.HasError):
                    OnPropertyChanged(nameof(HasError));
                    RaiseExecutionStateProperties();
                    RefreshProgressAnimationState();
                    break;
                case nameof(DashboardViewModel.ErrorMessage):
                    OnPropertyChanged(nameof(ErrorMessage));
                    RaiseExecutionStateProperties();
                    break;
                case nameof(DashboardViewModel.ProgressPercentage):
                    if (Dashboard.IsScanning && Dashboard.ProgressPercentage > _animatedProgressPercentage)
                    {
                        _animatedProgressPercentage = Math.Min(99, Dashboard.ProgressPercentage);
                    }

                    OnPropertyChanged(nameof(ProgressPercentage));
                    OnPropertyChanged(nameof(ProgressPercentageText));
                    RaiseDisplayedProgressProperties();
                    break;
                case nameof(DashboardViewModel.ProgressLabel):
                    OnPropertyChanged(nameof(ProgressLabel));
                    break;
                case nameof(DashboardViewModel.ElementsProcessedText):
                    OnPropertyChanged(nameof(ElementsProcessedText));
                    break;
                case nameof(DashboardViewModel.CurrentIssueCount):
                    OnPropertyChanged(nameof(CompletedSummaryText));
                    break;
            }
        }

        private void RefreshProgressAnimationState()
        {
            if (Dashboard.IsScanning)
            {
                StartProgressAnimation();
                return;
            }

            StopProgressAnimation(Dashboard.HasResults);
        }

        private void StartProgressAnimation()
        {
            if (!_scanAnimationWasRunning)
            {
                _animatedProgressPercentage = Math.Min(5, Math.Max(0, Dashboard.ProgressPercentage));
                _scanAnimationWasRunning = true;
            }

            if (!_progressAnimationTimer.IsEnabled)
            {
                _progressAnimationTimer.Start();
            }

            RaiseDisplayedProgressProperties();
        }

        private void StopProgressAnimation(bool complete)
        {
            if (_progressAnimationTimer.IsEnabled)
            {
                _progressAnimationTimer.Stop();
            }

            _scanAnimationWasRunning = false;
            _animatedProgressPercentage = complete ? 100 : 0;
            RaiseDisplayedProgressProperties();
        }

        private void AdvanceProgressAnimation()
        {
            if (!Dashboard.IsScanning)
            {
                StopProgressAnimation(Dashboard.HasResults);
                return;
            }

            var next = _animatedProgressPercentage;
            if (Dashboard.ProgressPercentage > _animatedProgressPercentage)
            {
                next = Math.Min(99, Dashboard.ProgressPercentage);
            }
            else if (_animatedProgressPercentage < 92)
            {
                var step = _animatedProgressPercentage < 15
                    ? 2.0
                    : _animatedProgressPercentage < 50
                        ? 1.0
                        : _animatedProgressPercentage < 80
                            ? 0.45
                            : 0.18;
                next = Math.Min(92, _animatedProgressPercentage + step);
            }

            if (Math.Abs(next - _animatedProgressPercentage) < 0.01)
            {
                return;
            }

            _animatedProgressPercentage = next;
            RaiseDisplayedProgressProperties();
        }

        private void RaiseDisplayedProgressProperties()
        {
            OnPropertyChanged(nameof(DisplayedProgressPercentage));
            OnPropertyChanged(nameof(DisplayedProgressPercentageText));
        }

        private void RaiseExecutionStateProperties()
        {
            OnPropertyChanged(nameof(IdleStateVisibility));
            OnPropertyChanged(nameof(ActiveStateVisibility));
            OnPropertyChanged(nameof(CompletedStateVisibility));
            OnPropertyChanged(nameof(ErrorStateVisibility));
            OnPropertyChanged(nameof(ExecutionStageTitle));
            OnPropertyChanged(nameof(ExecutionStageSubtitle));
            OnPropertyChanged(nameof(CompletedSummaryText));
            OnPropertyChanged(nameof(CompletedProfileText));
            RaiseDisplayedProgressProperties();

            if (ViewResultsCommand is RelayCommand viewResults)
            {
                viewResults.RaiseCanExecuteChanged();
            }

            if (SelectScopeCommand is RelayCommand selectScope)
            {
                selectScope.RaiseCanExecuteChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public sealed class ScanScopeOptionViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;

        public ScanScopeOptionViewModel(string label, ScanScope scope)
        {
            Label = label;
            Scope = scope;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Label { get; }

        public ScanScope Scope { get; }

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
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }

    public sealed class RunScanOptionViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;

        public RunScanOptionViewModel(string name, bool isSelected)
        {
            Name = name;
            _isSelected = isSelected;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Name { get; }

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
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }

    public sealed class ScanTargetCategoryViewModel : INotifyPropertyChanged
    {
        private bool _isSelected;

        public ScanTargetCategoryViewModel(string name, int elementCount, bool isSelected)
        {
            Name = name;
            ElementCount = elementCount;
            _isSelected = isSelected;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Name { get; }

        public int ElementCount { get; }

        public string CountText => ElementCount.ToString("n0", CultureInfo.InvariantCulture);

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
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }
}
