using System.Collections.ObjectModel;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Workspaces;

namespace trainer_companion.ViewModels.Navigation
{
    internal class SidePaneViewModel : ObservableObjectBase
    {
        public enum WorkspaceTypes
        {
            Institutions,
            Courses,
            Trainees
        }
        private Navigator _navigator;
        private bool _isNavigatingFromSidePane = true;
        public ObservableCollection<WorkspaceTypes> NavItems { get; } = new(Enum.GetValues<WorkspaceTypes>());
        private WorkspaceTypes _selectedWorkspace;

        public WorkspaceTypes SelectedWorkspace
        {
            get { return _selectedWorkspace; }
            set
            {
                if (value == _selectedWorkspace)
                {
                    return; // Prevent infinite loop.
                }

                _selectedWorkspace = value;

                if (_isNavigatingFromSidePane)
                {
                    _ = NavigateToSelectedWorkspaceAsync();
                }
                OnPropertyChanged();
            }
        }
        public SidePaneViewModel(Navigator n)
        {
            _navigator = n;
            SelectedWorkspace = WorkspaceTypes.Institutions;
        }

        private async Task NavigateToSelectedWorkspaceAsync()
        {
            switch (SelectedWorkspace)
            {
                case WorkspaceTypes.Institutions:
                    await _navigator.GoToAsync(new WorkspaceInstitutionsViewModel(_navigator));
                    SelectedWorkspace = SelectedWorkspace;
                    break;
                case WorkspaceTypes.Courses:
                    await _navigator.GoToAsync(new WorkspaceCoursesViewModel(_navigator, null));
                    SelectedWorkspace = SelectedWorkspace;
                    break;
                case WorkspaceTypes.Trainees:
                    await _navigator.GoToAsync(new WorkspaceTraineesViewModel(_navigator, null));
                    SelectedWorkspace = SelectedWorkspace;
                    break;
                default:
                    throw new ArgumentException($"Invalid navigation target: {SelectedWorkspace}");

            };
        }

        public ObservableObjectBase GetViewModelFromType(WorkspaceTypes type)
        {
            switch (type)
            {
                case WorkspaceTypes.Institutions:
                    return new WorkspaceInstitutionsViewModel(_navigator);
                case WorkspaceTypes.Courses:
                    return new WorkspaceCoursesViewModel(_navigator, null);
                default:
                    throw new ArgumentException($"Invalid workspace type target: {nameof(type)}");
            }
        }
        
        public static WorkspaceTypes GetTypeFromViewModel(ObservableObjectBase vm)
        {
            return vm switch
            {
                WorkspaceInstitutionsViewModel => WorkspaceTypes.Institutions,
                WorkspaceCoursesViewModel => WorkspaceTypes.Courses,
                _ => throw new ArgumentException($"Invalid workspace type target: {nameof(vm)}"),
            };
        }

        /// <summary>
        /// This method updates the selected workspace in the navigation side pane without navigating to it.
        /// Use it from the navigator to prevent infinite navigation loop.
        /// </summary>
        /// <param name="type"></param>
        public void UpdateSelectedUIWorkspace(WorkspaceTypes type)
        {
            _isNavigatingFromSidePane = false;
            SelectedWorkspace = type;
            _isNavigatingFromSidePane = true;
        }
    }
}
