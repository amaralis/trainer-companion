using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        public AllInstitutionsViewModel AllInstitutionsViewModel { get; } = new(); // Viewmodel for displaying all institutions.
        public CreateInstitutionViewModel CreateInstitutionViewModel { get; } = new(); // Viewmodel for creating a new institution.

        public WorkspaceInstitutionsViewModel()
        {
            // Subscribe to the InstitutionsListChanged event of the CreateInstitutionViewModel.
            CreateInstitutionViewModel.InstitutionsListChanged += OnInstitutionCreated;
        }

        public async Task InitializeChildrenAsync()
        {
            await AllInstitutionsViewModel.InitializeAsync(); // Initialize the AllInstitutionsViewModel when the workspace is created.
        }

        private async void OnInstitutionCreated(object? sender, EventArgs e)
        {
            await AllInstitutionsViewModel.InitializeAsync(); // Refresh the list of institutions when a new institution is created.
        }
    }
}
