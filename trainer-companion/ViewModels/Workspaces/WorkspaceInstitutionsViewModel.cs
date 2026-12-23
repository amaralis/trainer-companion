using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        public AllInstitutionsViewModel AllInstitutionsViewModel { get; set; }
        private ObservableObjectBase? _currentPane;

        public ObservableObjectBase? CurrentPane
        {
            get { return _currentPane; }
            set
            {
                _currentPane = value;
                OnPropertyChanged();
            }
        }

        public WorkspaceInstitutionsViewModel(Navigator n, int? institutionId)
        {
            _navigator = n;

            if (institutionId is int iId)
            {
                CurrentPane = new InstitutionManagementViewModel(iId);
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
            if (CurrentPane is AllInstitutionsViewModel aivm)
            {
                await aivm.InitializeAsync();
            }
            else if (CurrentPane is InstitutionManagementViewModel imvm)
            {
                await imvm.InitializeChildrenAsync();
            }
        }

        private async void OnViewAllInstitutionsClicked()
        {
            CurrentPane = new AllInstitutionsViewModel();
            await ((AllInstitutionsViewModel)CurrentPane).InitializeAsync();
        }
    }
}
