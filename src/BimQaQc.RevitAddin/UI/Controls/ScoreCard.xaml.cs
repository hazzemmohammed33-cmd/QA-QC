using System.Windows.Controls;
using BimQaQc.RevitAddin.UI;

namespace BimQaQc.RevitAddin.UI.Controls
{
    public partial class ScoreCard : UserControl
    {
        public ScoreCard()
        {
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }
    }
}
