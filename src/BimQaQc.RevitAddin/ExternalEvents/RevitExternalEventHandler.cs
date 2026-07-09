using System;
using System.Diagnostics;
using Autodesk.Revit.UI;

namespace BimQaQc.RevitAddin.ExternalEvents
{
    public sealed class RevitExternalEventHandler : IExternalEventHandler
    {
        private readonly Action<object> _sendResponse;
        private RevitRequestDispatcher? _dispatcher;

        public RevitExternalEventHandler(Action<object> sendResponse)
        {
            _sendResponse = sendResponse ?? throw new ArgumentNullException(nameof(sendResponse));
        }

        public void Initialize(RevitRequestDispatcher dispatcher)
        {
            _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        }

        public void Execute(UIApplication app)
        {
            if (_dispatcher == null)
            {
                _sendResponse(RevitRequestResponse.Failed("ExternalEvent", "The Revit request dispatcher is not initialized."));
                return;
            }

            while (_dispatcher.TryDequeue(out var request))
            {
                if (request == null)
                {
                    continue;
                }

                try
                {
                    var documentGuard = RevitRequestGuards.RequireActiveProjectDocument(app);
                    if (!documentGuard.Success)
                    {
                        _sendResponse(RevitRequestResponse.Failed(request.Name, documentGuard.Message ?? "Open a project before running this tool."));
                        continue;
                    }

                    request.Execute(app, _sendResponse);
                }
                catch (Exception exception)
                {
                    Trace.TraceError(
                        "BIM QA/QC request failed. Request={0}; Exception={1}; Message={2}",
                        request.Name,
                        exception.GetType().FullName,
                        exception.Message);

                    _sendResponse(RevitRequestResponse.Failed(request.Name, "The request failed. See the log for details."));
                }
                finally
                {
                    _dispatcher.MarkCompleted(request);
                }
            }
        }

        public string GetName()
        {
            return "BIM QA/QC Inspector ExternalEvent Handler";
        }
    }
}
