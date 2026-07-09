using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class DashboardView : UserControl
    {
        public DashboardView()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
