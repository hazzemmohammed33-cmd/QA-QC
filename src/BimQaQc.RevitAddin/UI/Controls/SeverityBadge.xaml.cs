using System.Windows.Controls;
using BimQaQc.RevitAddin.UI;

namespace BimQaQc.RevitAddin.UI.Controls
{
    public partial class SeverityBadge : UserControl
    {
        public SeverityBadge()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
