using System.Collections.ObjectModel;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Navigation
{
    internal class SidePaneViewModel : ObservableObjectBase
    {
        public enum WorkspaceTypes
        {
            Institutions,
            Courses
        }

        public ObservableCollection<WorkspaceTypes> NavItems { get; } = new(Enum.GetValues<WorkspaceTypes>());
        public WorkspaceTypes SelectedWorkspace { get; set; } = WorkspaceTypes.Institutions;
    }
}
