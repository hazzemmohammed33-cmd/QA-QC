using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class RuleBuilderView : UserControl
    {
        public RuleBuilderView()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
