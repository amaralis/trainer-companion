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

        public WorkspaceInstitutionsViewModel(Navigator n)
        {
            _navigator = n;
            
        }

        private async Task OnSelectedInstitutionChanged(int institutionId)
        {
        }

        public async Task InitializeChildrenAsync()
        {
        }
    }
}
