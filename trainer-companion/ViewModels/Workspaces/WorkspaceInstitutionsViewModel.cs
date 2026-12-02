using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        public AllInstitutionsViewModel AllInstitutionsViewModel { get; } = new(); // Viewmodel for displaying all institutions.
        public CreateInstitutionViewModel CreateInstitutionViewModel { get; } = new(); // Viewmodel for creating a new institution.

        public async Task InitializeChildrenAsync()
        {
            await AllInstitutionsViewModel.InitializeAsync(); // Initialize the AllInstitutionsViewModel when the workspace is created.
        }
    }
}
