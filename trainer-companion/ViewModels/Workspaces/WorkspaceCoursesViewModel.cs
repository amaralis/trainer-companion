using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Trainees;
using trainer_companion.ViewModels.Trainees;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private int? _currCourseId = null;
        public AllCoursesViewModel AllCoursesViewModel { get; private set; }
        public CourseTraineesViewModel CourseTraineesViewModel { get; private set; }
        public CourseSummaryViewModel CourseSummaryViewModel { get; private set; }

        public int? CurrCourseId
        {
            get { return _currCourseId; }
            set
            {
                _currCourseId = value;

                if (value is int newCourseId)
                {
                    CourseTraineesViewModel?.CourseId = newCourseId;
                }
            }
        }

        public WorkspaceCoursesViewModel(Navigator n, int? currCourseId)
        {
            _navigator = n;
            CurrCourseId = currCourseId!;
            AllCoursesViewModel = new AllCoursesViewModel(currCourseId);
            CourseSummaryViewModel = new CourseSummaryViewModel(null!);

            if (CurrCourseId is int courseId)
            {
                CourseTraineesViewModel = new CourseTraineesViewModel(courseId);
            }
            
            AllCoursesViewModel.NewCourseSelected += OnNewCourseSelected;
        }

        private async void OnNewCourseSelected(Course c)
        {
            CourseSummaryViewModel.Course = c;
            CurrCourseId = c.Id;
            CourseTraineesViewModel = new CourseTraineesViewModel(c.Id);
            await InitializeTraineesListAsync(c.Id);
        }

        public async Task InitializeChildrenAsync()
        {
            await AllCoursesViewModel.InitializeAsync();
        }

        public async Task InitializeTraineesListAsync(int courseId)
        {
            await CourseTraineesViewModel.GetTraineesByCourseIdAsync(courseId);
        }
    }
}
