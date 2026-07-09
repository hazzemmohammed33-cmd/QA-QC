using System.Collections.Generic;

namespace BimQaQc.Core.Scanning
{
    public sealed class ScanOptions
    {
        public string ProfileId { get; set; } = string.Empty;

        public ScanScope Scope { get; set; } = ScanScope.WholeModel;

        public List<string> SelectedCategories { get; set; } = new List<string>();

        public List<long> SelectedElementIds { get; set; } = new List<long>();
    }
}
