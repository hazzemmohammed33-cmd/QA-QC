using System;
using System.Collections.Generic;
using System.Threading;
using Autodesk.Revit.UI;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Rules;
using BimQaQc.Core.Scanning;
using BimQaQc.RevitAddin.RevitServices;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class TestRuleRequest : IRevitRequest
    {
        private readonly RuleDefinition _rule;
        private readonly ScanScope _scanScope;

        public TestRuleRequest(RuleDefinition rule, ScanScope scanScope = ScanScope.WholeModel)
        {
            _rule = rule ?? throw new ArgumentNullException(nameof(rule));
            _scanScope = scanScope;
        }

        public string Name => "TestRule";

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var profile = new QaProfile
            {
                Id = "rule-builder-dry-run",
                Name = "Rule Builder Dry Run",
                Description = "Temporary profile for testing one user-authored rule.",
                Rules = new List<RuleDefinition> { _rule }
            };

            var validation = ProfileValidator.Validate(profile);
            if (!validation.IsValid)
            {
                sendResponse(RevitRequestResponse.Failed(Name, string.Join("; ", validation.Errors)));
                return;
            }

            var options = new ScanOptions
            {
                Scope = _scanScope
            };

            IReadOnlyList<ElementSnapshot> snapshots;
            try
            {
                snapshots = new ElementSnapshotCollector().Collect(
                    uiapp.ActiveUIDocument,
                    options,
                    profile,
                    progress => sendResponse(RevitRequestResponse.Progress(
                        Name,
                        progress.Label,
                        new
                        {
                            completed = progress.Completed,
                            total = progress.Total,
                            percentage = progress.Percentage
                        })),
                    CancellationToken.None);
            }
            catch (OperationCanceledException)
            {
                sendResponse(RevitRequestResponse.Failed(Name, "Rule test cancelled.", new { cancelled = true }));
                return;
            }

            var result = new RuleEngine().Evaluate(profile, snapshots);
            result.Scope = _scanScope;

            sendResponse(RevitRequestResponse.Completed(
                Name,
                "Rule test completed.",
                new
                {
                    scanResult = result,
                    snapshotCount = snapshots.Count,
                    issueCount = result.Issues.Count
                }));
        }
    }
}
