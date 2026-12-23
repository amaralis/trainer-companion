using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private ObservableObjectBase? _currentPane;

        public ObservableObjectBase CurrentPane
        {
            get { return _currentPane!; }
            set
            {
                _currentPane = value;
                if (value is InstitutionManagementViewModel cmvm)
                {
                    cmvm.ViewAllInstitutionsClicked += OnViewAllInstitutionsClicked;
                }
                else if (value is AllInstitutionsViewModel acvm)
                {
                    acvm.NewInstitutionSelected += OnNewInstitutionSelected;
                }
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This workspace always displays either the institutions list pane, or a single institution management pane.
        /// </summary>
        /// <param name="n"></param>
        /// <param name="institutionId"></param>
        public WorkspaceInstitutionsViewModel(Navigator n, int? institutionId)
        {
            _navigator = n;

            if (institutionId is int cId)
            {
                CurrentPane = new InstitutionManagementViewModel(cId);
            }
            else
            {
                CurrentPane = new AllInstitutionsViewModel();
            }
        }

        private async void OnNewInstitutionSelected(int institutionId) // A new institution can only be selected from the all institutions list. Always instantiate new viewmodel when switching views or tabs.
        {
            CurrentPane = new InstitutionManagementViewModel(institutionId);
            await ((InstitutionManagementViewModel)CurrentPane).InitializeChildrenAsync();
        }

        /// <summary>
        /// This workspace will always display either the institutions list, or the institution overview tab when navigated to.
        /// </summary>
        /// <returns></returns>
        public async Task InitializeChildrenAsync()
        {
            if (CurrentPane is AllInstitutionsViewModel acvm)
            {
                await acvm.InitializeAsync();
            }
            else if (CurrentPane is InstitutionManagementViewModel cmvm)
            {
                await cmvm.InitializeChildrenAsync();
            }
        }

        private async void OnViewAllInstitutionsClicked()
        {
            CurrentPane = new AllInstitutionsViewModel();
            await ((AllInstitutionsViewModel)CurrentPane).InitializeAsync();
        }
    }
}
