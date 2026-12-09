using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Navigation;

namespace trainer_companion.ViewModels
{
    class MainWindowViewModel : ObservableObjectBase
    {
        public Navigator Navigator { get; }
        public SidePaneViewModel SidePaneViewModel { get; set; }

        public MainWindowViewModel(Navigator navigator, SidePaneViewModel sideNavVm)
        {
            Navigator = navigator;
            SidePaneViewModel = sideNavVm;

            navigator.Navigation += OnNavigation;
        }

        public void OnNavigation(SidePaneViewModel.WorkspaceTypes type)
        {
            SidePaneViewModel.UpdateSelectedUIWorkspace(type);
        }
    }
}
