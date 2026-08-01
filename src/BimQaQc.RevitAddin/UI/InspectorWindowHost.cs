using System;
using System.Windows;
using System.Windows.Interop;
using BimQaQc.RevitAddin.ExternalEvents;
using BimQaQc.RevitAddin.UI.ViewModels;

namespace BimQaQc.RevitAddin.UI
{
    public static class InspectorWindowHost
    {
        private static MainWindow? _window;
        private static RevitRequestDispatcher? _dispatcher;

        public static void Configure(RevitRequestDispatcher dispatcher)
        {
            _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
        }

        public static void ShowOrActivate(IntPtr ownerHandle, string projectName, string modelFileName, string projectGuid)
        {
            DesignResourceLoader.EnsureApplicationResources();

            if (_window != null)
            {
                if (_window.DataContext is MainViewModel viewModel)
                {
                    viewModel.UpdateDocumentContext(projectName, modelFileName, projectGuid);
                }

                if (_window.WindowState == WindowState.Minimized)
                {
                    _window.WindowState = WindowState.Normal;
                }

                _window.Activate();
                return;
            }

            _window = new MainWindow
            {
                DataContext = new MainViewModel(_dispatcher, projectName, modelFileName, projectGuid)
            };

            if (ownerHandle != IntPtr.Zero)
            {
                new WindowInteropHelper(_window).Owner = ownerHandle;
            }

            _window.Closed += (_, __) => _window = null;
            _window.Show();
        }

        public static void HandleRevitResponse(object response)
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher != null && !dispatcher.CheckAccess())
            {
                dispatcher.Invoke(() => HandleRevitResponse(response));
                return;
            }

            if (_window?.DataContext is MainViewModel viewModel)
            {
                viewModel.HandleRevitResponse(response);
            }
        }

        public static void Close()
        {
            if (_window == null)
            {
                return;
            }

            var window = _window;
            _window = null;
            window.Close();
        }
    }
}
