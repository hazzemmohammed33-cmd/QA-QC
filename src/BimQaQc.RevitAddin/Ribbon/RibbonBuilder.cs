using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;
using BimQaQc.RevitAddin.Commands;
using BimQaQc.RevitAddin.Ribbon.Availability;

namespace BimQaQc.RevitAddin.Ribbon
{
    public static class RibbonBuilder
    {
        private const string TabName = "BIM QA/QC";
        private const string PanelName = "Inspector";

        public static void Build(UIControlledApplication application)
        {
            EnsureTab(application);
            var panel = GetOrCreatePanel(application);
            AddOpenInspectorButton(panel);
        }

        private static void EnsureTab(UIControlledApplication application)
        {
            try
            {
                application.CreateRibbonTab(TabName);
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                // Revit throws if the tab already exists, including after reloads during development.
            }
        }

        private static RibbonPanel GetOrCreatePanel(UIControlledApplication application)
        {
            foreach (var panel in application.GetRibbonPanels(TabName))
            {
                if (panel.Name == PanelName)
                {
                    return panel;
                }
            }

            return application.CreateRibbonPanel(TabName, PanelName);
        }

        private static void AddOpenInspectorButton(RibbonPanel panel)
        {
            var assemblyPath = Assembly.GetExecutingAssembly().Location;
            var buttonData = new PushButtonData(
                "BimQaQc_OpenInspector",
                "Open\nInspector",
                assemblyPath,
                typeof(ShowQaPanelCommand).FullName)
            {
                AvailabilityClassName = typeof(ProjectDocumentAvailability).FullName,
                ToolTip = "Open the BIM QA/QC Inspector panel.",
                LongDescription = "Launches the BIM QA/QC Inspector modeless WPF window for the active project."
            };

            var button = (PushButton)panel.AddItem(buttonData);
            button.Image = LoadImage("BimQaQc16.png");
            button.LargeImage = LoadImage("BimQaQc32.png");
        }

        private static BitmapImage LoadImage(string fileName)
        {
            var assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            var iconPath = Path.Combine(assemblyDirectory ?? string.Empty, "Resources", "Icons", fileName);

            if (!File.Exists(iconPath))
            {
                return new BitmapImage();
            }

            var image = new BitmapImage();
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.UriSource = new Uri(iconPath, UriKind.Absolute);
            image.EndInit();
            image.Freeze();
            return image;
        }
    }
}
