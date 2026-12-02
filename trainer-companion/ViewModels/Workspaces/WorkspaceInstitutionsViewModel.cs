using trainer_companion.MVVM;
using trainer_companion.Views.Institutions;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceInstitutionsViewModel : ObservableObjectBase
    {
        public AllInstitutionsView AllInstitutionsView { get; } = new(); // View for displaying all institutions.
        public CreateInstitutionView CreateInstitutionView { get; } = new(); // View for creating a new institution.
    }
}
