using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BimQaQc.RevitAddin.UI.ViewModels
{
    public sealed class NavigationItemViewModel : INotifyPropertyChanged
    {
        private bool _isActive;

        public NavigationItemViewModel(InspectorViewKind kind, string title, string icon, string description)
        {
            Kind = kind;
            Title = title;
            Icon = icon;
            Description = description;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public InspectorViewKind Kind { get; }

        public string Title { get; }

        public string Icon { get; }

        public string Description { get; }

        public bool IsActive
        {
            get => _isActive;
            set
            {
                if (_isActive == value)
                {
                    return;
                }

                _isActive = value;
                OnPropertyChanged();
            }
        }

        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
