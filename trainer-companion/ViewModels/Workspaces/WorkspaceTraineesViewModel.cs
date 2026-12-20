using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Trainees;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceTraineesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private ObservableObjectBase? _currentPane;

        public ObservableObjectBase CurrentPane
        {
            get { return _currentPane!; }
            set
            {
                _currentPane = value;
                if (value is TraineeManagementViewModel tmvm)
                {
                    tmvm.ViewAllTraineesClicked += OnViewAllTraineesClicked;
                }
                else if (value is AllTraineesViewModel acvm)
                {
                    acvm.NewTraineeSelected += OnNewTraineeSelected;
                }
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This workspace always displays either the trainees list pane, or a single trainee management pane.
        /// </summary>
        /// <param name="n"></param>
        /// <param name="courseId"></param>
        public WorkspaceTraineesViewModel(Navigator n, int? traineeId)
        {
            _navigator = n;

            if (traineeId is int cId)
            {
                CurrentPane = new TraineeManagementViewModel(cId);
            }
            else
            {
                CurrentPane = new AllTraineesViewModel();
            }
        }

        private async void OnNewTraineeSelected(int traineeId) // A new trainee can only be selected from the all trainees list. Always instantiate new viewmodel when switching views or tabs.
        {
            CurrentPane = new TraineeManagementViewModel(traineeId);
            await ((TraineeManagementViewModel)CurrentPane).InitializeChildrenAsync();
        }

        /// <summary>
        /// This workspace will always display either the trainees list, or the trainee overview tab when navigated to.
        /// </summary>
        /// <returns></returns>
        public async Task InitializeChildrenAsync()
        {
            if (CurrentPane is AllTraineesViewModel acvm)
            {
                await acvm.InitializeAsync();
            }
            else if (CurrentPane is TraineeManagementViewModel csvm)
            {
                await csvm.InitializeChildrenAsync();
            }
        }

        private async void OnViewAllTraineesClicked()
        {
            CurrentPane = new AllTraineesViewModel();
            await ((AllTraineesViewModel)CurrentPane).InitializeAsync();
        }
    }
}
