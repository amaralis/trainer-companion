using System.Collections.ObjectModel;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Notes;

namespace trainer_companion.ViewModels.Trainees
{
    internal class TraineeManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private TraineeOverviewViewModel _traineeOverviewViewModel;
        private EnrollNewTraineeViewModel _enrollNewTraineeViewModel;
        private TraineeCoursesViewModel _traineeCoursesViewModel;
        private TraineeNotesViewModel _traineeNotesViewModel;
        private bool _isOverviewTabSelected;
        private bool _isCoursesTabSelected;
        private bool _isNotesTabSelected;
        private int _traineeId;
        public ICommand ViewAllTraineesCommand { get; private set; }
        public Action ViewAllTraineesClicked { get; set; }


        public TraineeNotesViewModel TraineeNotesViewModel
        {
            get { return _traineeNotesViewModel; }
            set
            {
                _traineeNotesViewModel = value;
                OnPropertyChanged();
            }
        }

        public TraineeCoursesViewModel TraineeCoursesViewModel
        {
            get { return _traineeCoursesViewModel; }
            set
            {
                _traineeCoursesViewModel = value;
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
                    OnCoursesTabSelected();
                }
            }
        }

        public bool IsNotesTabSelected
        {
            get { return _isNotesTabSelected; }
            set
            {
                _isNotesTabSelected = value;
                if (value)
                {
                    OnNotesTabSelected();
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
            get { return _traineeOverviewViewModel; }
            set
            {
                _traineeOverviewViewModel = value;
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
            
            TraineeNotesViewModel = new TraineeNotesViewModel(traineeId);
            _ = TraineeNotesViewModel.InitializeAsync();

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
            await TraineeOverviewViewModel.UpdateAsync();
        }
        
        public async void OnCoursesTabSelected()
        {
            await TraineeCoursesViewModel.UpdateAsync();
        }
        
        public async void OnNotesTabSelected()
        {
            await TraineeNotesViewModel.UpdateAsync();
        }
    }
}
