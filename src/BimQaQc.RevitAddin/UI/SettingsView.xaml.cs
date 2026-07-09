using System.Windows.Controls;

namespace BimQaQc.RevitAddin.UI
{
    public partial class SettingsView : UserControl
    {
        public SettingsView()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
