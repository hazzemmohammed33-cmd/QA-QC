using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BimQaQc.Core.Issues;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;
using BimQaQc.Infrastructure.Files;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.ExternalEvents.Requests;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class RuleBuilderViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
    {
        private readonly RevitRequestDispatcher? _dispatcher;
        private readonly ProfileFileStore _profileFileStore;
        private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>(StringComparer.Ordinal);

        private QaProfile? _selectedProfile;
        private RuleDefinition? _selectedRule;
        private string _ruleName = string.Empty;
        private bool _isRuleEnabled = true;
        private string _categoryFilter = string.Empty;
        private string _parameterName = string.Empty;
        private RuleOperator _selectedOperator = RuleOperator.NotEmpty;
        private string? _expectedValue;
        private string _allowedValuesText = string.Empty;
        private IssueSeverity _selectedSeverity = IssueSeverity.Error;
        private string _message = string.Empty;
        private string? _fixSuggestion;
        private IssueDiscipline _selectedDiscipline = IssueDiscipline.Architecture;
        private string _statusText = "Choose a profile or create a new rule.";
        private string _dryRunStatus = "No rule test has run.";

        public RuleBuilderViewModel(
            RevitRequestDispatcher? dispatcher = null,
            ProfileFileStore? profileFileStore = null)
        {
            _dispatcher = dispatcher;
            _profileFileStore = profileFileStore ?? new ProfileFileStore();

            Profiles = new ObservableCollection<QaProfile>(LoadProfiles());
            Rules = new ObservableCollection<RuleDefinition>();
            CategoryOptions = new ObservableCollection<string>
            {
                "Doors",
                "Windows",
                "Walls",
                "Rooms",
                "Spaces",
                "Sheets",
                "Views",
                "Families",
                "Model Elements",
                "Assets",
                "MEP Elements"
            };
            OperatorOptions = new ObservableCollection<RuleOperator>(
                Enum.GetValues(typeof(RuleOperator)).Cast<RuleOperator>());
            SeverityOptions = new ObservableCollection<IssueSeverity>(
                Enum.GetValues(typeof(IssueSeverity)).Cast<IssueSeverity>());
            DisciplineOptions = new ObservableCollection<IssueDiscipline>(
                Enum.GetValues(typeof(IssueDiscipline)).Cast<IssueDiscipline>());
            ValidationMessages = new ObservableCollection<string>();

            NewRuleCommand = new RelayCommand(_ => NewRule());
            SaveRuleCommand = new RelayCommand(_ => SaveRule(), _ => CanSaveRule);
            TestRuleCommand = new RelayCommand(_ => TestRule(), _ => CanTestRule);
            DeleteRuleCommand = new RelayCommand(_ => DeleteRule(), _ => SelectedRule != null);

            SelectedProfile = Profiles.FirstOrDefault();
            if (SelectedRule == null)
            {
                NewRule();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

        public ObservableCollection<QaProfile> Profiles { get; }

        public ObservableCollection<RuleDefinition> Rules { get; }

        public ObservableCollection<string> CategoryOptions { get; }

        public ObservableCollection<RuleOperator> OperatorOptions { get; }

        public ObservableCollection<IssueSeverity> SeverityOptions { get; }

        public ObservableCollection<IssueDiscipline> DisciplineOptions { get; }

        public ObservableCollection<string> ValidationMessages { get; }

        public ICommand SaveRuleCommand { get; }

        public ICommand TestRuleCommand { get; }

        public ICommand DeleteRuleCommand { get; }

        public ICommand NewRuleCommand { get; }

        public QaProfile? SelectedProfile
        {
            get => _selectedProfile;
            set
            {
                if (_selectedProfile == value)
                {
                    return;
                }

                _selectedProfile = value;
                RefreshRules();
                OnPropertyChanged();
                OnPropertyChanged(nameof(ProfileSummary));
                RaiseCommandStates();
            }
        }

        public RuleDefinition? SelectedRule
        {
            get => _selectedRule;
            set
            {
                if (_selectedRule == value)
                {
                    return;
                }

                _selectedRule = value;
                ApplyRuleToDraft(value);
                OnPropertyChanged();
                RaiseCommandStates();
            }
        }

        public string RuleName
        {
            get => _ruleName;
            set => SetDraftValue(ref _ruleName, value ?? string.Empty);
        }

        public bool IsRuleEnabled
        {
            get => _isRuleEnabled;
            set => SetDraftValue(ref _isRuleEnabled, value);
        }

        public string CategoryFilter
        {
            get => _categoryFilter;
            set => SetDraftValue(ref _categoryFilter, value ?? string.Empty);
        }

        public string ParameterName
        {
            get => _parameterName;
            set => SetDraftValue(ref _parameterName, value ?? string.Empty);
        }

        public RuleOperator SelectedOperator
        {
            get => _selectedOperator;
            set
            {
                if (_selectedOperator == value)
                {
                    return;
                }

                _selectedOperator = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(UsesAllowedValues));
                OnPropertyChanged(nameof(UsesExpectedValue));
                ValidateCurrentRule();
                RaiseCommandStates();
            }
        }

        public string? ExpectedValue
        {
            get => _expectedValue;
            set => SetDraftValue(ref _expectedValue, value);
        }

        public string AllowedValuesText
        {
            get => _allowedValuesText;
            set => SetDraftValue(ref _allowedValuesText, value ?? string.Empty);
        }

        public IssueSeverity SelectedSeverity
        {
            get => _selectedSeverity;
            set
            {
                if (_selectedSeverity == value)
                {
                    return;
                }

                _selectedSeverity = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsErrorSeverity));
                OnPropertyChanged(nameof(IsWarningSeverity));
                OnPropertyChanged(nameof(IsInfoSeverity));
                RaiseCommandStates();
            }
        }

        public bool IsErrorSeverity
        {
            get => SelectedSeverity == IssueSeverity.Error;
            set
            {
                if (value)
                {
                    SelectedSeverity = IssueSeverity.Error;
                }
            }
        }

        public bool IsWarningSeverity
        {
            get => SelectedSeverity == IssueSeverity.Warning;
            set
            {
                if (value)
                {
                    SelectedSeverity = IssueSeverity.Warning;
                }
            }
        }

        public bool IsInfoSeverity
        {
            get => SelectedSeverity == IssueSeverity.Info;
            set
            {
                if (value)
                {
                    SelectedSeverity = IssueSeverity.Info;
                }
            }
        }

        public string Message
        {
            get => _message;
            set => SetDraftValue(ref _message, value ?? string.Empty);
        }

        public string? FixSuggestion
        {
            get => _fixSuggestion;
            set => SetDraftValue(ref _fixSuggestion, value);
        }

        public IssueDiscipline SelectedDiscipline
        {
            get => _selectedDiscipline;
            set => SetDraftValue(ref _selectedDiscipline, value);
        }

        public string StatusText
        {
            get => _statusText;
            private set
            {
                if (_statusText == value)
                {
                    return;
                }

                _statusText = value;
                OnPropertyChanged();
            }
        }

        public string DryRunStatus
        {
            get => _dryRunStatus;
            private set
            {
                if (_dryRunStatus == value)
                {
                    return;
                }

                _dryRunStatus = value;
                OnPropertyChanged();
            }
        }

        public string ProfileSummary => SelectedProfile == null
            ? "No profile selected."
            : SelectedProfile.Name + " - " + Rules.Count.ToString(CultureInfo.InvariantCulture) + " rules";

        public bool UsesAllowedValues => SelectedOperator == RuleOperator.InAllowedValues;

        public bool UsesExpectedValue => SelectedOperator == RuleOperator.Equals ||
                                         SelectedOperator == RuleOperator.NotEquals ||
                                         SelectedOperator == RuleOperator.Contains ||
                                         SelectedOperator == RuleOperator.StartsWith ||
                                         SelectedOperator == RuleOperator.RegexMatch ||
                                         SelectedOperator == RuleOperator.NumericGreaterThan ||
                                         SelectedOperator == RuleOperator.NumericLessThan;

        public bool HasErrors => _errors.Count > 0;

        private bool CanSaveRule => SelectedProfile != null && !HasBlockingDraftGaps();

        private bool CanTestRule => !HasBlockingDraftGaps();

        public IEnumerable GetErrors(string? propertyName)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                return _errors.Values.SelectMany(item => item).ToList();
            }

            return _errors.TryGetValue(propertyName!, out var errors)
                ? errors
                : Enumerable.Empty<string>();
        }

        public bool ValidateCurrentRule()
        {
            ClearErrors();

            AddRequiredTextError(nameof(RuleName), RuleName, "Rule name is required.");
            AddRequiredTextError(nameof(CategoryFilter), CategoryFilter, "Category is required.");
            AddRequiredTextError(nameof(Message), Message, "Message is required.");

            if (RequiresParameter(SelectedOperator))
            {
                AddRequiredTextError(nameof(ParameterName), ParameterName, "Parameter is required.");
            }

            if (UsesExpectedValue)
            {
                AddRequiredTextError(nameof(ExpectedValue), ExpectedValue, "Expected value is required.");
            }

            if (UsesAllowedValues && ParseAllowedValues().Count == 0)
            {
                AddError(nameof(AllowedValuesText), "Allowed values must contain at least one value.");
            }

            if ((SelectedOperator == RuleOperator.NumericGreaterThan || SelectedOperator == RuleOperator.NumericLessThan) &&
                !string.IsNullOrWhiteSpace(ExpectedValue) &&
                !double.TryParse(ExpectedValue, NumberStyles.Float, CultureInfo.InvariantCulture, out _))
            {
                AddError(nameof(ExpectedValue), "Expected value must be numeric.");
            }

            var temporaryProfile = new QaProfile
            {
                Id = SelectedProfile?.Id ?? "rule-builder-validation",
                Name = SelectedProfile?.Name ?? "Rule Builder Validation",
                Description = SelectedProfile?.Description ?? string.Empty,
                Rules = new List<RuleDefinition> { BuildRuleFromDraft() }
            };

            foreach (var error in ProfileValidator.Validate(temporaryProfile).Errors)
            {
                AddSummaryMessage(error);
            }

            RefreshValidationMessages();
            OnPropertyChanged(nameof(HasErrors));
            RaiseCommandStates();
            return !HasErrors;
        }

        public void HandleRevitResponse(RevitRequestResponse response)
        {
            if (response == null || response.RequestName != "TestRule")
            {
                return;
            }

            if (response.Type == "OperationProgress")
            {
                DryRunStatus = response.Message;
                return;
            }

            if (response.Type == "OperationCompleted")
            {
                var issueCount = ReadInt(response.Payload, "issueCount");
                var snapshotCount = ReadInt(response.Payload, "snapshotCount");
                DryRunStatus = "Rule test completed: " +
                    issueCount.ToString(CultureInfo.InvariantCulture) +
                    " issues across " +
                    snapshotCount.ToString(CultureInfo.InvariantCulture) +
                    " elements.";
                StatusText = DryRunStatus;
                return;
            }

            if (response.Type == "ActionFailed")
            {
                DryRunStatus = response.Message;
                StatusText = response.Message;
            }
        }

        private void NewRule()
        {
            _selectedRule = null;
            OnPropertyChanged(nameof(SelectedRule));
            ApplyRuleToDraft(null);
            StatusText = "New rule draft ready.";
            RaiseCommandStates();
        }

        private void SaveRule()
        {
            if (!ValidateCurrentRule() || SelectedProfile == null)
            {
                StatusText = "Fix validation errors before saving.";
                return;
            }

            var rule = BuildRuleFromDraft();
            try
            {
                if (SelectedRule == null)
                {
                    SelectedProfile.Rules.Add(rule);
                    Rules.Add(rule);
                    _selectedRule = rule;
                    OnPropertyChanged(nameof(SelectedRule));
                }
                else
                {
                    CopyRule(rule, SelectedRule);
                }

                var path = _profileFileStore.Save(SelectedProfile);
                StatusText = "Rule saved to " + Path.GetFileName(path) + ".";
                OnPropertyChanged(nameof(ProfileSummary));
                RaiseCommandStates();
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is InvalidOperationException)
            {
                StatusText = "Rule save failed: " + exception.Message;
            }
        }

        private void TestRule()
        {
            if (!ValidateCurrentRule())
            {
                StatusText = "Fix validation errors before testing.";
                return;
            }

            if (_dispatcher == null)
            {
                DryRunStatus = "Open a Revit project before testing this rule.";
                StatusText = DryRunStatus;
                return;
            }

            var result = _dispatcher.Enqueue(new TestRuleRequest(BuildRuleFromDraft(), ScanScope.WholeModel));
            if (!result.Success)
            {
                DryRunStatus = result.Message ?? "Rule test request was rejected.";
                StatusText = DryRunStatus;
                return;
            }

            DryRunStatus = "Rule test queued.";
            StatusText = DryRunStatus;
        }

        private void DeleteRule()
        {
            if (SelectedProfile == null || SelectedRule == null)
            {
                return;
            }

            if (SelectedProfile.Rules.Count <= 1)
            {
                StatusText = "A profile must contain at least one rule.";
                return;
            }

            var rule = SelectedRule;
            SelectedProfile.Rules.Remove(rule);
            Rules.Remove(rule);
            SelectedRule = Rules.FirstOrDefault();

            try
            {
                _profileFileStore.Save(SelectedProfile);
                StatusText = "Rule deleted.";
                OnPropertyChanged(nameof(ProfileSummary));
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException || exception is InvalidOperationException)
            {
                StatusText = "Rule delete failed: " + exception.Message;
            }
        }

        private void RefreshRules()
        {
            Rules.Clear();

            if (SelectedProfile?.Rules != null)
            {
                foreach (var rule in SelectedProfile.Rules)
                {
                    Rules.Add(rule);
                }
            }

            SelectedRule = Rules.FirstOrDefault();
            OnPropertyChanged(nameof(ProfileSummary));
        }

        private void ApplyRuleToDraft(RuleDefinition? rule)
        {
            _ruleName = rule?.Name ?? string.Empty;
            _isRuleEnabled = rule?.IsEnabled ?? true;
            _categoryFilter = rule?.CategoryFilter ?? string.Empty;
            _parameterName = rule?.ParameterName ?? string.Empty;
            _selectedOperator = rule?.Operator ?? RuleOperator.NotEmpty;
            _expectedValue = rule?.ExpectedValue;
            _allowedValuesText = rule?.AllowedValues == null ? string.Empty : string.Join(", ", rule.AllowedValues);
            _selectedSeverity = rule?.Severity ?? IssueSeverity.Error;
            _message = rule?.Message ?? string.Empty;
            _fixSuggestion = rule?.FixSuggestion;
            _selectedDiscipline = rule?.AssignedDiscipline ?? IssueDiscipline.Architecture;

            OnPropertyChanged(nameof(RuleName));
            OnPropertyChanged(nameof(IsRuleEnabled));
            OnPropertyChanged(nameof(CategoryFilter));
            OnPropertyChanged(nameof(ParameterName));
            OnPropertyChanged(nameof(SelectedOperator));
            OnPropertyChanged(nameof(ExpectedValue));
            OnPropertyChanged(nameof(AllowedValuesText));
            OnPropertyChanged(nameof(SelectedSeverity));
            OnPropertyChanged(nameof(IsErrorSeverity));
            OnPropertyChanged(nameof(IsWarningSeverity));
            OnPropertyChanged(nameof(IsInfoSeverity));
            OnPropertyChanged(nameof(Message));
            OnPropertyChanged(nameof(FixSuggestion));
            OnPropertyChanged(nameof(SelectedDiscipline));
            OnPropertyChanged(nameof(UsesAllowedValues));
            OnPropertyChanged(nameof(UsesExpectedValue));

            ClearErrors();
            RefreshValidationMessages();
        }

        private RuleDefinition BuildRuleFromDraft()
        {
            return new RuleDefinition
            {
                Id = SelectedRule == null || string.IsNullOrWhiteSpace(SelectedRule.Id)
                    ? BuildRuleId(RuleName)
                    : SelectedRule.Id,
                Name = RuleName?.Trim() ?? string.Empty,
                IsEnabled = IsRuleEnabled,
                CategoryFilter = CategoryFilter?.Trim() ?? string.Empty,
                ParameterName = ParameterName?.Trim() ?? string.Empty,
                Operator = SelectedOperator,
                ExpectedValue = string.IsNullOrWhiteSpace(ExpectedValue) ? null : ExpectedValue!.Trim(),
                AllowedValues = ParseAllowedValues(),
                Severity = SelectedSeverity,
                Message = Message?.Trim() ?? string.Empty,
                FixSuggestion = string.IsNullOrWhiteSpace(FixSuggestion) ? null : FixSuggestion!.Trim(),
                AssignedDiscipline = SelectedDiscipline
            };
        }

        private static void CopyRule(RuleDefinition source, RuleDefinition target)
        {
            target.Id = source.Id;
            target.Name = source.Name;
            target.IsEnabled = source.IsEnabled;
            target.CategoryFilter = source.CategoryFilter;
            target.ParameterName = source.ParameterName;
            target.Operator = source.Operator;
            target.ExpectedValue = source.ExpectedValue;
            target.AllowedValues = source.AllowedValues;
            target.Severity = source.Severity;
            target.Message = source.Message;
            target.FixSuggestion = source.FixSuggestion;
            target.AssignedDiscipline = source.AssignedDiscipline;
        }

        private List<string> ParseAllowedValues()
        {
            return (AllowedValuesText ?? string.Empty)
                .Split(new[] { ',', ';', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(value => value.Trim())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static string BuildRuleId(string value)
        {
            var source = string.IsNullOrWhiteSpace(value) ? "custom-rule" : value.Trim();
            var characters = source
                .ToLowerInvariant()
                .Select(character => char.IsLetterOrDigit(character) ? character : '-')
                .ToArray();

            var collapsed = new string(characters);
            while (collapsed.Contains("--"))
            {
                collapsed = collapsed.Replace("--", "-");
            }

            collapsed = collapsed.Trim('-');
            return string.IsNullOrWhiteSpace(collapsed)
                ? "custom-rule"
                : collapsed;
        }

        private IEnumerable<QaProfile> LoadProfiles()
        {
            var profiles = new Dictionary<string, QaProfile>(StringComparer.OrdinalIgnoreCase);

            foreach (var profile in _profileFileStore.LoadAll())
            {
                profiles[profile.Id] = profile;
            }

            var bundledDirectory = ResolveBundledProfileDirectory();
            if (bundledDirectory != null)
            {
                var bundledProfiles = ProfileLoader.LoadDirectory(bundledDirectory);
                if (bundledProfiles.Success)
                {
                    foreach (var profile in bundledProfiles.Value!)
                    {
                        if (!profiles.ContainsKey(profile.Id))
                        {
                            profiles[profile.Id] = profile;
                        }
                    }
                }
            }

            if (profiles.Count == 0)
            {
                profiles["custom-rules"] = CreateFallbackProfile();
            }

            return profiles.Values.OrderBy(profile => profile.Name, StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static QaProfile CreateFallbackProfile()
        {
            return new QaProfile
            {
                Id = "custom-rules",
                Name = "Custom Rules",
                Description = "User-created validation rules.",
                Rules = new List<RuleDefinition>
                {
                    new RuleDefinition
                    {
                        Id = "mark-required",
                        Name = "Mark required",
                        CategoryFilter = "Model Elements",
                        ParameterName = "Mark",
                        Operator = RuleOperator.NotEmpty,
                        Severity = IssueSeverity.Warning,
                        Message = "Mark is required.",
                        FixSuggestion = "Fill Mark before delivery.",
                        AssignedDiscipline = IssueDiscipline.BimCoordination
                    }
                }
            };
        }

        private static string? ResolveBundledProfileDirectory()
        {
            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var directory = new DirectoryInfo(assemblyDirectory ?? AppDomain.CurrentDomain.BaseDirectory);

            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, "profiles");
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            return null;
        }

        private bool HasBlockingDraftGaps()
        {
            if (SelectedProfile == null ||
                string.IsNullOrWhiteSpace(RuleName) ||
                string.IsNullOrWhiteSpace(CategoryFilter) ||
                string.IsNullOrWhiteSpace(Message))
            {
                return true;
            }

            if (RequiresParameter(SelectedOperator) && string.IsNullOrWhiteSpace(ParameterName))
            {
                return true;
            }

            if (UsesExpectedValue && string.IsNullOrWhiteSpace(ExpectedValue))
            {
                return true;
            }

            return UsesAllowedValues && ParseAllowedValues().Count == 0;
        }

        private static bool RequiresParameter(RuleOperator ruleOperator)
        {
            return ruleOperator == RuleOperator.NotEmpty ||
                   ruleOperator == RuleOperator.Equals ||
                   ruleOperator == RuleOperator.NotEquals ||
                   ruleOperator == RuleOperator.Contains ||
                   ruleOperator == RuleOperator.StartsWith ||
                   ruleOperator == RuleOperator.RegexMatch ||
                   ruleOperator == RuleOperator.InAllowedValues ||
                   ruleOperator == RuleOperator.NumericGreaterThan ||
                   ruleOperator == RuleOperator.NumericLessThan;
        }

        private void AddRequiredTextError(string propertyName, string? value, string message)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                AddError(propertyName, message);
            }
        }

        private void AddError(string propertyName, string message)
        {
            if (!_errors.TryGetValue(propertyName, out var propertyErrors))
            {
                propertyErrors = new List<string>();
                _errors[propertyName] = propertyErrors;
            }

            if (!propertyErrors.Contains(message))
            {
                propertyErrors.Add(message);
                AddSummaryMessage(message);
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }
        }

        private void AddSummaryMessage(string message)
        {
            if (!ValidationMessages.Contains(message))
            {
                ValidationMessages.Add(message);
            }
        }

        private void ClearErrors()
        {
            var changedProperties = _errors.Keys.ToList();
            _errors.Clear();
            ValidationMessages.Clear();

            foreach (var propertyName in changedProperties)
            {
                ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
            }

            OnPropertyChanged(nameof(HasErrors));
        }

        private void RefreshValidationMessages()
        {
            if (ValidationMessages.Count == 0)
            {
                ValidationMessages.Add("Validation ready.");
            }
        }

        private void SetDraftValue<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return;
            }

            field = value;
            OnPropertyChanged(propertyName);
            ValidateCurrentRule();
            RaiseCommandStates();
        }

        private void RaiseCommandStates()
        {
            if (SaveRuleCommand is RelayCommand save)
            {
                save.RaiseCanExecuteChanged();
            }

            if (TestRuleCommand is RelayCommand test)
            {
                test.RaiseCanExecuteChanged();
            }

            if (DeleteRuleCommand is RelayCommand delete)
            {
                delete.RaiseCanExecuteChanged();
            }
        }

        private static int ReadInt(object? payload, string propertyName)
        {
            if (payload == null)
            {
                return 0;
            }

            var value = payload
                .GetType()
                .GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase)
                ?.GetValue(payload);

            if (value is int intValue)
            {
                return intValue;
            }

            return int.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
                ? parsed
                : 0;
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
