using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class IssuesView : UserControl
    {
        public IssuesView()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
