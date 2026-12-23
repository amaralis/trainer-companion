using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Trainees;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private CourseOverviewViewModel? _courseOverviewViewModel;
        private EnrollNewTraineeViewModel? _enrollNewTraineeViewModel;
        private CourseTraineesViewModel _courseTraineesViewModel;
        private bool _isTraineesTabSelected;
        private bool _isOverviewTabSelected;
        private int _courseId;
        private bool _isEnrollingTrainee;
        public ICommand ViewAllCoursesCommand { get; private set; }
        public ICommand EnrollTraineeCommand { get; private set; }
        public Action ViewAllCoursesClicked { get; set; }

        public CourseTraineesViewModel CourseTraineesViewModel
        {
            get { return _courseTraineesViewModel; }
            set
            {
                _courseTraineesViewModel = value;
                OnPropertyChanged();
            }
        }

        public EnrollNewTraineeViewModel EnrollNewTraineeViewModel
        {
            get { return _enrollNewTraineeViewModel!; }
            set
            {
                _enrollNewTraineeViewModel = value;
                OnPropertyChanged();
            }
        }

        public bool IsEnrollingTrainee
        {
            get { return _isEnrollingTrainee; }
            set
            {
                _isEnrollingTrainee = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
        public bool IsOverviewTabSelected
        {
            get { return _isOverviewTabSelected; }
            set
            {
                _isOverviewTabSelected = value;

                if (value)
                {
                    OnOverviewTabSelected();
                }
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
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

        public CourseOverviewViewModel CourseOverviewViewModel
        {
            get { return _courseOverviewViewModel!; }
            set
            {
                _courseOverviewViewModel = value;
                OnPropertyChanged();
            }
        }

        public InstitutionManagementViewModel(int courseId)
        {
            _courseId = courseId;

            CourseTraineesViewModel = new(courseId);
            _ = CourseTraineesViewModel.InitializeAsync();

            CourseOverviewViewModel = new CourseOverviewViewModel(courseId);
            _ = CourseOverviewViewModel.InitializeAsync();

            EnrollNewTraineeViewModel = new(courseId);
            EnrollNewTraineeViewModel.NewTraineeEnrolled += OnNewTraineeEnrolled;
            EnrollNewTraineeViewModel.CancelEnrollTrainee += OnCancelEnrollTrainee;

            ViewAllCoursesCommand = new BtnClickNoArgsRelayCommand(OnViewAllCoursesClicked);
            EnrollTraineeCommand = new BtnClickNoArgsRelayCommand(OnEnrollTraineeClicked);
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
            await CourseTraineesViewModel.UpdateAsync();
        }

        public async void OnOverviewTabSelected()
        {
            await CourseOverviewViewModel.UpdateAsync();
        }

        private void OnEnrollTraineeClicked()
        {
            EnrollNewTraineeViewModel = new(_courseId);
            EnrollNewTraineeViewModel.NewTraineeEnrolled += OnNewTraineeEnrolled;
            EnrollNewTraineeViewModel.CancelEnrollTrainee += OnCancelEnrollTrainee;
            IsEnrollingTrainee = true;
        }

        private async void OnNewTraineeEnrolled()
        {
            try
            {
                await CourseTraineesViewModel.UpdateAsync();
                await CourseOverviewViewModel.UpdateAsync();
                IsEnrollingTrainee = false;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error updating trainees or course overview data after enrollment for course with id {_courseId}:\n{ex}");
            }
        }

        private void OnCancelEnrollTrainee()
        {
            IsEnrollingTrainee = false;
        }
    }
}
