using System.Diagnostics;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    internal class TraineeOverviewViewModel : ObservableObjectBase
    {
        private readonly TraineeRepository _traineeRepository = new();
        private Trainee? _trainee;
        private int _traineeId;
        public Trainee Trainee
        {
            get { return _trainee!; }
            set
            {
                _trainee = value;

                if (_traineeId != value.Id)
                {
                    _traineeId = value.Id;
                }

                OnPropertyChanged();
            }
        }

        public TraineeOverviewViewModel(int traineeId)
        {
            _traineeId = traineeId;
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                Trainee = await _traineeRepository.GetById(_traineeId);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainee with id {_traineeId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }

        }

        public async Task UpdateAsync()
        {
            try
            {
                IsLoading = true;
                Trainee = await _traineeRepository.GetById(_traineeId);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainee with id {_traineeId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
