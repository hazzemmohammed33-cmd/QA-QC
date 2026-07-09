using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class IssueDetailPanel : UserControl
    {
        public IssueDetailPanel()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
