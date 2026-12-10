using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private int? _currCourseId = null;
        public AllCoursesViewModel AllCoursesViewModel { get; private set; }

        public int? CurrCourseId
        {
            get { return _currCourseId; }
            set { _currCourseId = value; }
        }

        public WorkspaceCoursesViewModel(Navigator n, int? currCourseId)
        {
            _navigator = n;
            CurrCourseId = currCourseId!;
            AllCoursesViewModel = new AllCoursesViewModel(currCourseId);
        }

        public async Task InitializeChildrenAsync()
        {
            await AllCoursesViewModel.InitializeAsync();
        }
    }
}
