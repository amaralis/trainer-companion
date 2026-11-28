using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace trainer_companion.MVVM
{
    /// <summary>
    /// Provides notification support for changes to property values.
    /// </summary>
    /// <remarks>Inherit from this class to enable property change notifications. Call OnPropertyChanged to notify subscribers of property changes.</remarks>
    abstract class ObservableObjectBase : INotifyPropertyChanged
    {
        private bool _isLoading;

        public bool IsLoading
        {
            get { return _isLoading; }
            protected set 
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }

        public string ErrorMessage { get; protected set; } = string.Empty;
        public event PropertyChangedEventHandler? PropertyChanged;

        public void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
