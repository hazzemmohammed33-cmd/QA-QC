using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using BimQaQc.Core.Fixes;

namespace BimQaQc.RevitAddin.UI
{
    public partial class FixPreviewDialog : Window
    {
        public FixPreviewDialog(IEnumerable<FixPreview> fixes)
        {
            Fixes = new ObservableCollection<FixPreview>(fixes ?? Enumerable.Empty<FixPreview>());
            SummaryText = Fixes.Count.ToString(CultureInfo.InvariantCulture) + " proposed fixes ready for review.";
            DataContext = this;
            DesignResourceLoader.EnsureApplicationResources();
            DesignResourceLoader.EnsureMerged(Resources);
            InitializeComponent();
        }

        public ObservableCollection<FixPreview> Fixes { get; }

        public string SummaryText { get; }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
