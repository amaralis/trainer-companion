using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase
    {
        private Course? _currCourse;

        public Course CurrCourse
        {
            get { return _currCourse!; }
            set { _currCourse = value; }
        }

        public WorkspaceCoursesViewModel(Navigator n, Course? currCourse)
        {
            CurrCourse = currCourse!;
        }
    }
}
