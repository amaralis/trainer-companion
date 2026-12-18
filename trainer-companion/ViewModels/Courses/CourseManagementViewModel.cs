using trainer_companion.Interfaces;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
		private CourseSummaryViewModel? _courseSummaryViewModel;

		public CourseSummaryViewModel CourseSummaryViewModel
		{
			get { return _courseSummaryViewModel!; }
			set {
                _courseSummaryViewModel = value;
                OnPropertyChanged();
            }
		}

		public CourseManagementViewModel(int courseId)
		{
			CourseSummaryViewModel = new CourseSummaryViewModel(courseId);
        }

        public async Task InitializeChildrenAsync()
        {
            await CourseSummaryViewModel.InitializeAsync();
        }
    }
}
