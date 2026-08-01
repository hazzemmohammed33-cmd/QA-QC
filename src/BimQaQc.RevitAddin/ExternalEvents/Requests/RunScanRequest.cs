using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using Autodesk.Revit.UI;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using BimQaQc.Core.Scanning;
using BimQaQc.Infrastructure.Files;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.RevitServices;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class RunScanRequest : IRevitRequest
    {
        public RunScanRequest(
            ScanOptions? scanOptions = null,
            string? profileDirectory = null,
            CancellationToken cancellationToken = default)
        {
            ScanOptions = scanOptions ?? new ScanOptions
            {
                ProfileId = "general-model-qa",
                Scope = ScanScope.WholeModel
            };
            ProfileDirectory = profileDirectory;
            CancellationToken = cancellationToken;
        }

        public string Name => "RunScan";

        public ScanOptions ScanOptions { get; }

        public string? ProfileDirectory { get; }

        public CancellationToken CancellationToken { get; }

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var profileResult = LoadProfile();
            if (!profileResult.Success)
            {
                sendResponse(RevitRequestResponse.Failed(Name, profileResult.Message ?? "Failed to load QA profile."));
                return;
            }

            var collector = new ElementSnapshotCollector();
            IReadOnlyList<ElementSnapshot> snapshots;
            try
            {
                sendResponse(RevitRequestResponse.Progress(
                    Name,
                    "Preparing scan scope.",
                    new
                    {
                        completed = 0,
                        total = 0,
                        percentage = 1
                    }));

                snapshots = collector.Collect(
                    uiapp.ActiveUIDocument,
                    ScanOptions,
                    profileResult.Value,
                    progress => sendResponse(RevitRequestResponse.Progress(
                        Name,
                        progress.Label,
                        new
                        {
                            completed = progress.Completed,
                            total = progress.Total,
                            percentage = progress.Percentage
                        })),
                    CancellationToken);
            }
            catch (OperationCanceledException)
            {
                sendResponse(RevitRequestResponse.Failed(
                    Name,
                    "Scan cancelled.",
                    new { cancelled = true }));
                return;
            }

            sendResponse(RevitRequestResponse.Progress(Name, "OperationProgress: evaluating collected snapshots."));

            var result = new RuleEngine().Evaluate(profileResult.Value!, snapshots);
            result.Scope = ScanOptions.Scope;
            var context = RevitDocumentContext.Create(uiapp.ActiveUIDocument.Document);

            sendResponse(RevitRequestResponse.Completed(
                Name,
                "Scan completed.",
                new
                {
                    scanResult = result,
                    snapshotCount = snapshots.Count,
                    issueCount = result.Issues.Count,
                    projectGuid = context.Success ? context.Value!.ProjectGuid : "local-project",
                    projectName = context.Success ? context.Value!.ProjectName : "Unknown Project",
                    fileName = context.Success ? context.Value!.FileName : "Unknown Model",
                    revitVersion = context.Success ? context.Value!.RevitVersion : string.Empty
                }));
        }

        private BimQaQc.Core.Contracts.OperationResult<QaProfile> LoadProfile()
        {
            var profiles = LoadProfiles();
            if (!profiles.Success)
            {
                return BimQaQc.Core.Contracts.OperationResult<QaProfile>.Fail(profiles.Message ?? "Failed to load QA profiles.");
            }

            var profileId = string.IsNullOrWhiteSpace(ScanOptions.ProfileId)
                ? "general-model-qa"
                : ScanOptions.ProfileId;

            var profile = profiles.Value!.FirstOrDefault(item =>
                string.Equals(item.Id, profileId, StringComparison.OrdinalIgnoreCase));

            return profile == null
                ? BimQaQc.Core.Contracts.OperationResult<QaProfile>.Fail("QA profile was not found: " + profileId)
                : BimQaQc.Core.Contracts.OperationResult<QaProfile>.Ok(profile);
        }

        private BimQaQc.Core.Contracts.OperationResult<IReadOnlyList<QaProfile>> LoadProfiles()
        {
            var directories = ResolveProfileDirectories();
            if (directories.Count == 0)
            {
                return BimQaQc.Core.Contracts.OperationResult<IReadOnlyList<QaProfile>>.Fail("Profile directory was not found.");
            }

            var profiles = new Dictionary<string, QaProfile>(StringComparer.OrdinalIgnoreCase);
            foreach (var directory in directories)
            {
                var result = ProfileLoader.LoadDirectory(directory);
                if (!result.Success)
                {
                    return BimQaQc.Core.Contracts.OperationResult<IReadOnlyList<QaProfile>>.Fail(result.Message ?? "Failed to load QA profiles.");
                }

                foreach (var profile in result.Value!)
                {
                    profiles[profile.Id] = profile;
                }
            }

            return BimQaQc.Core.Contracts.OperationResult<IReadOnlyList<QaProfile>>.Ok(
                profiles.Values.OrderBy(profile => profile.Name, StringComparer.OrdinalIgnoreCase).ToList());
        }

        private IReadOnlyList<string> ResolveProfileDirectories()
        {
            if (!string.IsNullOrWhiteSpace(ProfileDirectory) && Directory.Exists(ProfileDirectory))
            {
                return new[] { ProfileDirectory! };
            }

            var directories = new List<string>();
            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var directory = new DirectoryInfo(assemblyDirectory ?? AppDomain.CurrentDomain.BaseDirectory);

            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, "profiles");
                if (Directory.Exists(candidate))
                {
                    directories.Add(candidate);
                    break;
                }

                directory = directory.Parent;
            }

            var userProfileDirectory = new ProfileFileStore().ProfileDirectory;
            if (Directory.Exists(userProfileDirectory))
            {
                directories.Add(userProfileDirectory);
            }

            return directories;
        }
    }
}
