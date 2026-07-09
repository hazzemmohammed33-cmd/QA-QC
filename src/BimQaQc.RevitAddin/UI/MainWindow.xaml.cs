using System.Windows;

namespace BimQaQc.RevitAddin.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
