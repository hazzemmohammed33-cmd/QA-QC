using System;
using System.Linq;
using System.Windows;

namespace BimQaQc.RevitAddin.UI
{
    internal static class DesignResourceLoader
    {
        private const string DesignSystemResourcePath =
            "pack://application:,,,/BimQaQc.RevitAddin;component/UI/Styles/DesignSystem.xaml";

        public static void EnsureApplicationResources()
        {
            var application = Application.Current;
            if (application == null)
            {
                application = new Application
                {
                    ShutdownMode = ShutdownMode.OnExplicitShutdown
                };
            }

            EnsureMerged(application.Resources);
        }

        public static void EnsureMerged(ResourceDictionary resources)
        {
            if (resources == null)
            {
                throw new ArgumentNullException(nameof(resources));
            }

            if (resources.MergedDictionaries.Any(IsDesignSystemDictionary))
            {
                return;
            }

            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri(DesignSystemResourcePath, UriKind.Absolute)
            });
        }

        private static bool IsDesignSystemDictionary(ResourceDictionary dictionary)
        {
            return dictionary.Source != null
                && string.Equals(dictionary.Source.OriginalString, DesignSystemResourcePath, StringComparison.OrdinalIgnoreCase);
        }
    }
}
