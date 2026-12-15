using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Trainees;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private int? _currCourseId = null;
        public AllCoursesViewModel AllCoursesViewModel { get; private set; }
        public AllTraineesViewModel AllTraineesViewModel { get; private set; }
        public CourseSummaryViewModel CourseSummaryViewModel { get; private set; }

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
            AllTraineesViewModel = new AllTraineesViewModel();
            CourseSummaryViewModel = new CourseSummaryViewModel(null!);
            
            AllCoursesViewModel.NewCourseSelected += OnNewCourseSelected;
        }

        private void OnNewCourseSelected(Course c)
        {
            CourseSummaryViewModel.Course = c;
        }

        public async Task InitializeChildrenAsync()
        {
            await AllCoursesViewModel.InitializeAsync();
        }

        public async Task InitializeTraineesListAsync()
        {
            await AllTraineesViewModel.InitializeAsync();
        }
    }
}
