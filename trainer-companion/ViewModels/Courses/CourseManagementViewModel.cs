using System.Collections.ObjectModel;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
		private CourseOverviewViewModel? _courseOverviewViewModel;
        private int _selectedTabIndex;
        private bool _isTraineesTabSelected;
        private int _courseId;
        public ICommand ViewAllCoursesCommand { get; private set; }
        public Action ViewAllCoursesClicked { get; set; }
        private ObservableCollection<Trainee> _courseTrainees;

        public ObservableCollection<Trainee> CourseTrainees
        {
            get { return _courseTrainees; }
            set { _courseTrainees = value; }
        }

        public bool IsTraineesTabSelected
        {
            get { return _isTraineesTabSelected; }
            set
            {
                _isTraineesTabSelected = value;
                if (value)
                {
                    OnTraineesTabSelected();
                }
            }
        }

        public int SelectedTabIndex
        {
            get { return _selectedTabIndex; }
            set
            {
                if (_selectedTabIndex == value)
                {
                    return;
                }

                _selectedTabIndex = value;
                OnPropertyChanged();
            }
        }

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
            _courseId = courseId;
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

        public async void OnTraineesTabSelected()
        {
            TraineeRepository tr = new TraineeRepository();
            List<Trainee> lt = await tr.GetByCourseIdAsync(_courseId);

            foreach (Trainee t in lt)
            {
                CourseTrainees.Add(t);
            }
        }
    }
}
