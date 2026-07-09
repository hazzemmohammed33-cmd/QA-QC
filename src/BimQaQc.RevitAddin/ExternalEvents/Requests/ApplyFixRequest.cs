using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.Core.Contracts;
using BimQaQc.Core.Fixes;
using BimQaQc.RevitAddin.ExternalEvents;

namespace BimQaQc.RevitAddin.ExternalEvents.Requests
{
    public sealed class ApplyFixRequest : IRevitRequest
    {
        public ApplyFixRequest(IReadOnlyCollection<FixPreview>? fixBatch = null)
        {
            FixBatch = fixBatch ?? Array.Empty<FixPreview>();
        }

        public string Name => "ApplyFix";

        public IReadOnlyCollection<FixPreview> FixBatch { get; }

        public void Execute(UIApplication uiapp, Action<object> sendResponse)
        {
            var documentResult = RequireProjectDocument(uiapp);
            if (!documentResult.Success)
            {
                sendResponse(RevitRequestResponse.Failed(Name, documentResult.Message ?? "Open a project before applying fixes."));
                return;
            }

            if (FixBatch.Count == 0)
            {
                sendResponse(RevitRequestResponse.Failed(Name, "Select fixable issues before applying auto-fix."));
                return;
            }

            var doc = documentResult.Value!;
            var results = new List<FixResult>();
            var successCount = 0;
            var skippedCount = 0;
            var failedCount = 0;

            using (var group = new TransactionGroup(doc, "BIM QA/QC Auto-Fix"))
            {
                if (group.Start() != TransactionStatus.Started)
                {
                    sendResponse(RevitRequestResponse.Failed(Name, "Could not start BIM QA/QC Auto-Fix transaction group."));
                    return;
                }

                foreach (var preview in FixBatch)
                {
                    var result = ApplyPreview(doc, preview);
                    results.Add(result);

                    if (result.Success)
                    {
                        successCount++;
                    }
                    else if (result.Skipped)
                    {
                        skippedCount++;
                    }
                    else
                    {
                        failedCount++;
                    }
                }

                if (successCount > 0)
                {
                    var groupStatus = group.Assimilate();
                    if (groupStatus != TransactionStatus.Committed)
                    {
                        failedCount += successCount;
                        successCount = 0;
                    }
                }
                else
                {
                    group.RollBack();
                }
            }

            var message = "Auto-fix completed: " +
                          successCount.ToString(CultureInfo.InvariantCulture) +
                          " applied, " +
                          skippedCount.ToString(CultureInfo.InvariantCulture) +
                          " skipped, " +
                          failedCount.ToString(CultureInfo.InvariantCulture) +
                          " failed.";

            sendResponse(RevitRequestResponse.Completed(
                Name,
                message,
                new
                {
                    successCount,
                    skippedCount,
                    failedCount,
                    results
                }));
        }

        private static OperationResult<Document> RequireProjectDocument(UIApplication uiapp)
        {
            var uidoc = uiapp?.ActiveUIDocument;
            if (uidoc?.Document == null)
            {
                return OperationResult<Document>.Fail("Open a project before applying fixes.");
            }

            var doc = uidoc.Document;
            if (doc.IsFamilyDocument)
            {
                return OperationResult<Document>.Fail("This tool works only in project documents.");
            }

            if (doc.IsReadOnly)
            {
                return OperationResult<Document>.Fail("This document is read-only.");
            }

            return OperationResult<Document>.Ok(doc);
        }

        private static FixResult ApplyPreview(Document doc, FixPreview preview)
        {
            var validation = ValidatePreview(preview);
            if (!validation.Success)
            {
                return FixResult.Skip(preview, validation.Message ?? "Fix preview is invalid.");
            }

            // Resolve stale records with Document.GetElement at the last possible moment.
            var element = doc.GetElement(new ElementId(preview.ElementId));
            if (element == null)
            {
                return FixResult.Skip(preview, "Element no longer exists and was skipped.");
            }

            var ownership = CheckWorksharing(doc, element);
            if (!ownership.Success)
            {
                return FixResult.Skip(preview, ownership.Message ?? "Element is owned by another user and was skipped.");
            }

            var parameterResult = ResolveWritableTextParameter(element, preview.ParameterName);
            if (!parameterResult.Success)
            {
                return FixResult.Skip(preview, parameterResult.Message ?? "Parameter cannot be edited.");
            }

            var parameter = parameterResult.Value!;
            var currentValue = parameter.AsString();
            if (ShouldRespectOldValue(preview.OldValue) &&
                !string.Equals(currentValue ?? string.Empty, preview.OldValue ?? string.Empty, StringComparison.Ordinal))
            {
                return FixResult.Skip(preview, "Current parameter value changed since preview and was skipped.");
            }

            if (string.Equals(currentValue ?? string.Empty, preview.NewValue ?? string.Empty, StringComparison.Ordinal))
            {
                return FixResult.Skip(preview, "No change is required.");
            }

            using (var transaction = new Transaction(doc, "Apply BIM QA/QC fix"))
            {
                try
                {
                    if (transaction.Start() != TransactionStatus.Started)
                    {
                        return FixResult.Fail(preview, "Could not start fix transaction.");
                    }

                    // Parameter.Set is called only after preview, storage, and read-only guards pass.
                    parameter.Set(preview.NewValue ?? string.Empty);
                    var status = transaction.Commit();
                    if (status != TransactionStatus.Committed)
                    {
                        return FixResult.Fail(preview, "Fix transaction did not commit.");
                    }

                    return FixResult.Applied(preview, "Fix applied.");
                }
                catch (Exception exception) when (exception is Autodesk.Revit.Exceptions.InvalidOperationException || exception is ArgumentException)
                {
                    if (transaction.HasStarted() && !transaction.HasEnded())
                    {
                        transaction.RollBack();
                    }

                    return FixResult.Fail(preview, "Fix failed: " + exception.Message);
                }
            }
        }

        private static OperationResult ValidatePreview(FixPreview preview)
        {
            if (preview == null)
            {
                return OperationResult.Fail("Fix preview is required.");
            }

            if (preview.ElementId <= 0)
            {
                return OperationResult.Fail("Fix preview does not include a valid element id.");
            }

            if (string.IsNullOrWhiteSpace(preview.ParameterName))
            {
                return OperationResult.Fail("Fix preview does not include a parameter name.");
            }

            if (string.IsNullOrWhiteSpace(preview.NewValue))
            {
                return OperationResult.Fail("Fix preview does not include a new value.");
            }

            return OperationResult.Ok();
        }

        private static OperationResult CheckWorksharing(Document doc, Element element)
        {
            if (!doc.IsWorkshared)
            {
                return OperationResult.Ok();
            }

            var status = WorksharingUtils.GetCheckoutStatus(doc, element.Id);
            if (status == CheckoutStatus.OwnedByOtherUser)
            {
                return OperationResult.Fail("Element is owned by another user and was skipped.");
            }

            return OperationResult.Ok();
        }

        private static OperationResult<Parameter> ResolveWritableTextParameter(Element element, string parameterName)
        {
            var parameters = element.GetParameters(parameterName)
                ?.Where(parameter => parameter != null && parameter.StorageType != StorageType.None)
                .ToList() ?? new List<Parameter>();

            if (parameters.Count == 0)
            {
                var fallback = element.LookupParameter(parameterName);
                if (fallback != null)
                {
                    parameters.Add(fallback);
                }
            }

            if (parameters.Count == 0)
            {
                return OperationResult<Parameter>.Fail("Parameter was not found.");
            }

            if (parameters.Count > 1)
            {
                return OperationResult<Parameter>.Fail("Parameter name is ambiguous on this element.");
            }

            var parameter = parameters[0];
            if (parameter.IsReadOnly)
            {
                return OperationResult<Parameter>.Fail("Parameter is read-only for this element.");
            }

            if (parameter.StorageType != StorageType.String)
            {
                return OperationResult<Parameter>.Fail("Only text parameters are supported by auto-fix in this MVP.");
            }

            return OperationResult<Parameter>.Ok(parameter);
        }

        private static bool ShouldRespectOldValue(string? oldValue)
        {
            return !string.IsNullOrWhiteSpace(oldValue) &&
                   !string.Equals(oldValue, "(current model value)", StringComparison.OrdinalIgnoreCase);
        }
    }
}
