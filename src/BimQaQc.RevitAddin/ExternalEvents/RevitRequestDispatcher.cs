using System;
using System.Collections.Generic;
using Autodesk.Revit.UI;
using BimQaQc.Core.Contracts;

namespace BimQaQc.RevitAddin.ExternalEvents
{
    public sealed class RevitRequestDispatcher : IDisposable
    {
        public static readonly ISet<string> LongRunningRequestNames = new HashSet<string>
        {
            "RunScan",
            "TestRule",
            "ApplyFix",
            "ExportReport"
        };

        private readonly object _gate = new object();
        private readonly Queue<IRevitRequest> _requests = new Queue<IRevitRequest>();
        private readonly HashSet<string> _pendingOrRunning = new HashSet<string>();
        private readonly ExternalEvent _externalEvent;
        private bool _disposed;

        public RevitRequestDispatcher(ExternalEvent externalEvent)
        {
            _externalEvent = externalEvent ?? throw new ArgumentNullException(nameof(externalEvent));
        }

        public OperationResult Enqueue(IRevitRequest request)
        {
            if (request == null)
            {
                return OperationResult.Fail("Request payload is invalid.");
            }

            lock (_gate)
            {
                if (LongRunningRequestNames.Contains(request.Name) && _pendingOrRunning.Contains(request.Name))
                {
                    return OperationResult.Fail(request.Name + " is already running.");
                }

                _requests.Enqueue(request);

                if (LongRunningRequestNames.Contains(request.Name))
                {
                    _pendingOrRunning.Add(request.Name);
                }
            }

            _externalEvent.Raise();
            return OperationResult.Ok();
        }

        public bool TryDequeue(out IRevitRequest? request)
        {
            lock (_gate)
            {
                if (_requests.Count == 0)
                {
                    request = null;
                    return false;
                }

                request = _requests.Dequeue();
                return true;
            }
        }

        public void MarkCompleted(IRevitRequest request)
        {
            if (request == null)
            {
                return;
            }

            lock (_gate)
            {
                _pendingOrRunning.Remove(request.Name);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _externalEvent.Dispose();
        }
    }
}
