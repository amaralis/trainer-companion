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
        public ObservableCollection<Trainee> Trainees { get; } = new();

        public async Task InitializeAsync()
        {
            Trainees.Clear();
            IsLoading = true;

            try
            {
                var trainees = await _traineeRepository.GetAllTraineesAsync();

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
