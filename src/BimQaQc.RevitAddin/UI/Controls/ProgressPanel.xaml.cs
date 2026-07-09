using System.Windows.Controls;
using BimQaQc.RevitAddin.UI;

namespace BimQaQc.RevitAddin.UI.Controls
{
    public partial class ProgressPanel : UserControl
    {
        public ProgressPanel()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
