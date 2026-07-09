using System;
using System.Globalization;
using System.IO;

namespace BimQaQc.RevitAddin.Diagnostics
{
    internal static class AddinLogger
    {
        public static void LogException(string operation, Exception exception)
        {
            try
            {
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "BimQaQc",
                    "Logs");
                Directory.CreateDirectory(folder);

                var path = Path.Combine(folder, "addin.log");
                var timestamp = DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture);
                File.AppendAllText(
                    path,
                    timestamp + " " + operation + Environment.NewLine
                    + exception.ToString() + Environment.NewLine
                    + Environment.NewLine);
            }
            catch
            {
                // Revit should still receive the command failure even if diagnostic logging is unavailable.
            }
        }
    }
}
