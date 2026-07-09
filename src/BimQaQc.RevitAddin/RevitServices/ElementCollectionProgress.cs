namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class ElementCollectionProgress
    {
        public ElementCollectionProgress(int completed, int total, string label)
        {
            Completed = completed;
            Total = total;
            Label = label;
        }

        public int Completed { get; }

        public int Total { get; }

        public string Label { get; }

        public int Percentage => Total <= 0 ? 0 : (int)((Completed / (double)Total) * 100);
    }
}
