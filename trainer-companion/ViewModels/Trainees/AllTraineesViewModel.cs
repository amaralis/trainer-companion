using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    internal class AllTraineesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private TraineeRepository _traineeRepository = new();
        private Trainee? _selectedTrainee;
        private int? _selectedTraineeId;
        public ObservableCollection<Trainee> Trainees { get; } = new();
        public Action<int>? NewTraineeSelected { get; set; }

        public Trainee SelectedTrainee
        {
            get { return _selectedTrainee!; }
            set
            {
                _selectedTrainee = value;
                SelectedTraineeId = _selectedTrainee.Id;
            }
        }

        private int? SelectedTraineeId
        {
            get { return _selectedTraineeId!; }
            set
            {
                if (value != _selectedTraineeId)
                {
                    _selectedTraineeId = value;

                    if (_selectedTraineeId is int scId)
                    {
                        NewTraineeSelected?.Invoke(scId);
                    }

                    OnPropertyChanged();
                }
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                var trainees = await _traineeRepository.GetAllTraineesAsync();
                Trainees.Clear();

                foreach (Trainee t in trainees)
                {
                    Trainees.Add(t);
                }

            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainees: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
