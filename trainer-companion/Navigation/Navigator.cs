using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Navigation;

namespace trainer_companion.Navigation
{
    class Navigator : ObservableObjectBase
    {
        private readonly Stack<ObservableObjectBase> _history = new();
        private ObservableObjectBase? _current;
        public event Action<SidePaneViewModel.WorkspaceTypes>? Navigation;
        private bool _isNavigating = false;

        public ObservableObjectBase? Current
        {
            get => _current;
            private set { _current = value; OnPropertyChanged(); }
        }

        public async Task GoToAsync(ObservableObjectBase next)
        {
            if (_isNavigating) return;

            _isNavigating = true;
            if (Current is not null) _history.Push(Current);
            Current = next;
            if (Current is IAsyncInitializable initializable) await initializable.InitializeAsync(); // TODO: Get rid of this if no workspace viewmodels implement IAsyncInitializable.
            if (Current is IAsyncChildrenInitializable childrenInitializable) await childrenInitializable.InitializeChildrenAsync();

            _isNavigating = false;
            OnNavigation(SidePaneViewModel.GetTypeFromViewModel(next));
        }

        public async Task BackAsync()
        {
            if (_history.Count > 0) Current = _history.Pop();
            if (Current is IAsyncInitializable initializable) await initializable.InitializeAsync(); // TODO: Get rid of this if no workspace viewmodels implement IAsyncInitializable.
            if (Current is IAsyncChildrenInitializable childrenInitializable) await childrenInitializable.InitializeChildrenAsync();
        }

        /// <summary>
        /// Method used to trigger UI updates after navigation.
        /// </summary>
        /// <param name="type"></param>
        public void OnNavigation(SidePaneViewModel.WorkspaceTypes type)
        {
            Navigation?.Invoke(type);
        }
    }
}
