using trainer_companion.Interfaces;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
		private CourseOverviewViewModel? _courseOverviewViewModel;

		public CourseOverviewViewModel CourseOverviewViewModel
		{
			get { return _courseOverviewViewModel!; }
			set
            {
                _courseOverviewViewModel = value;
                OnPropertyChanged();
            }
		}

		public CourseManagementViewModel(int courseId)
		{
			CourseOverviewViewModel = new CourseOverviewViewModel(courseId);
        }

        public async Task InitializeChildrenAsync()
        {
            await CourseOverviewViewModel.InitializeAsync();
        }
    }
}
