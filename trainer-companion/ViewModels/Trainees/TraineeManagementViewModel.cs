using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Trainees
{
    internal class TraineeManagementViewModel : ObservableObjectBase
    {
        private TraineeOverviewViewModel? _TraineeOverviewViewModel;
        private EnrollNewTraineeViewModel _enrollNewTraineeViewModel;
        private bool _isOverviewTabSelected;
        private bool _isCoursesTabSelected;
        private int _traineeId;
        public ICommand ViewAllTraineesCommand { get; private set; }
        public Action ViewAllTraineesClicked { get; set; }
        private TraineeCoursesViewModel _TraineeCoursesViewModel;

        public TraineeCoursesViewModel TraineeCoursesViewModel
        {
            get { return _TraineeCoursesViewModel; }
            set
            {
                _TraineeCoursesViewModel = value;
                OnPropertyChanged();
            }
        }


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
        public bool IsCoursesTabSelected
        {
            get { return _isCoursesTabSelected; }
            set
            {
                _isCoursesTabSelected = value;

                if (value)
                {
                    OnOverviewTabSelected();
                }
            }
        }

        public EnrollNewTraineeViewModel EnrollNewTraineeViewModel
        {
            get { return _enrollNewTraineeViewModel!; }
            set { _enrollNewTraineeViewModel = value; }
        }

        public TraineeOverviewViewModel TraineeOverviewViewModel
        {
            get { return _TraineeOverviewViewModel!; }
            set
            {
                _TraineeOverviewViewModel = value;
                OnPropertyChanged();
            }
        }

        public TraineeManagementViewModel(int traineeId)
        {
            _traineeId = traineeId;

            TraineeCoursesViewModel = new(traineeId);
            _ = TraineeCoursesViewModel.InitializeAsync();

            TraineeOverviewViewModel = new TraineeOverviewViewModel(traineeId);
            _ = TraineeOverviewViewModel.InitializeAsync();

            ViewAllTraineesCommand = new BtnClickNoArgsRelayCommand(OnViewAllTraineesClicked);
        }

        public async Task InitializeChildrenAsync()
        {
            await TraineeOverviewViewModel.InitializeAsync();
        }

        private void OnViewAllTraineesClicked()
        {
            ViewAllTraineesClicked?.Invoke();
        }

        public async void OnOverviewTabSelected()
        {
            await TraineeOverviewViewModel.UpdateTraineeData();
        }
    }
}
