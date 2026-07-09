using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.Ribbon;
using BimQaQc.RevitAddin.UI;

namespace BimQaQc.RevitAddin
{
    public sealed class App : IExternalApplication
    {
        private RevitRequestDispatcher? _dispatcher;

        public Result OnStartup(UIControlledApplication application)
        {
            DesignResourceLoader.EnsureApplicationResources();

            var handler = new RevitExternalEventHandler(InspectorWindowHost.HandleRevitResponse);
            var externalEvent = ExternalEvent.Create(handler);
            _dispatcher = new RevitRequestDispatcher(externalEvent);
            handler.Initialize(_dispatcher);
            InspectorWindowHost.Configure(_dispatcher);

            RibbonBuilder.Build(application);
            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            InspectorWindowHost.Close();
            _dispatcher?.Dispose();
            _dispatcher = null;
            return Result.Succeeded;
        }
    }
}
