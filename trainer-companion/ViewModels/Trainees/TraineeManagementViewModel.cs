using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Notes;
using trainer_companion.ViewModels.Courses;
using trainer_companion.ViewModels.Notes;

namespace trainer_companion.ViewModels.Trainees
{
    internal class TraineeManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private TraineeOverviewViewModel _traineeOverviewViewModel;
        private EnrollNewTraineeViewModel? _enrollNewTraineeViewModel;
        private TraineeCoursesViewModel _traineeCoursesViewModel;
        private TraineeNotesViewModel _traineeNotesViewModel;
        private CreateNoteViewModel? _createNoteViewModel;
        private bool _isOverviewTabSelected;
        private bool _isCoursesTabSelected;
        private bool _isNotesTabSelected;
        private bool _isAddingNewNote;
        private int _traineeId;
        public ICommand ViewAllTraineesCommand { get; private set; }
        public ICommand AddNewNoteCommand { get; private set; }
        public ICommand CancelAddNewNoteCommand { get; private set; }
        public Action? ViewAllTraineesClicked { get; set; }

        public bool IsAddingNewNote
        {
            get { return _isAddingNewNote; }
            set
            {
                _isAddingNewNote = value;
                OnPropertyChanged();
            }
        }

        public CreateNoteViewModel CreateNoteViewModel
        {
            get { return _createNoteViewModel!; }
            set
            {
                _createNoteViewModel = value;
                OnPropertyChanged();
            }
        }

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

        /// <summary>
        /// Referenced on the WPF side.
        /// </summary>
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

        /// <summary>
        /// Referenced on the WPF side.
        /// </summary>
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

            _traineeCoursesViewModel = new(traineeId);
            _ = TraineeCoursesViewModel.InitializeAsync();

            _traineeOverviewViewModel = new TraineeOverviewViewModel(traineeId);
            _ = TraineeOverviewViewModel.InitializeAsync();
            
            _traineeNotesViewModel = new TraineeNotesViewModel(traineeId);
            _ = TraineeNotesViewModel.InitializeAsync();

            ViewAllTraineesCommand = new BtnClickNoArgsRelayCommand(OnViewAllTraineesClicked);
            AddNewNoteCommand = new BtnClickNoArgsRelayCommand(OnAddNewNoteClicked);
            CancelAddNewNoteCommand = new BtnClickNoArgsRelayCommand(OnCancelAddNewNoteClicked);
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

        private async void OnAddNewNoteClicked()
        {
            CreateNoteViewModel = new CreateNoteViewModel(_traineeId);
            CreateNoteViewModel.NewNoteAdded += OnNewNoteAdded;
            CreateNoteViewModel.CancelAddNewNote += OnCancelAddNewNoteClicked;
            IsAddingNewNote = true;
        }

        private void OnNewNoteAdded()
        {
            TraineeNotesViewModel.UpdateAsync();
            IsAddingNewNote = false;
        }

        private void OnCancelAddNewNoteClicked()
        {
            IsAddingNewNote = false;
        }
    }
}
