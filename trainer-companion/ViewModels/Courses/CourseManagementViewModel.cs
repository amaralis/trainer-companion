using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
		private CourseOverviewViewModel? _courseOverviewViewModel;
        public ICommand ViewAllCoursesCommand { get; private set; }
        public Action ViewAllCoursesClicked { get; set; }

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
            ViewAllCoursesCommand = new BtnClickNoArgsRelayCommand(OnViewAllCoursesClicked);
        }

        public async Task InitializeChildrenAsync()
        {
            await CourseOverviewViewModel.InitializeAsync();
        }

        private void OnViewAllCoursesClicked()
        {
            ViewAllCoursesClicked?.Invoke();
        }
    }
}
