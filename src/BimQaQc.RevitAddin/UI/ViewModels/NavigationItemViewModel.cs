namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class NavigationItemViewModel
    {
        public NavigationItemViewModel(InspectorViewKind kind, string title, string icon, string description)
        {
            Kind = kind;
            Title = title;
            Icon = icon;
            Description = description;
        }

        public InspectorViewKind Kind { get; }

        public string Title { get; }

        public string Icon { get; }

        public string Description { get; }
    }
}
