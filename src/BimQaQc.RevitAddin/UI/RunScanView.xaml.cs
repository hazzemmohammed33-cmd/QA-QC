using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class RunScanView : UserControl
    {
        public RunScanView()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
