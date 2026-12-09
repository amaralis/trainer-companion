using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    class EnrollNewTraineeViewModel : ObservableObjectBase
    {
        private readonly TraineeRepository _traineeRepository = new(); // Repository for managing trainee data.
        public string Name { get; set; } = String.Empty; // The name of the trainee to be created.
        public string Email { get; set; } = String.Empty; // The email address of the trainee to be created.
        public required Course Course { get; set; } // The _course associated with the trainee to be created.
        public ICommand AddTraineeCommand { get; } // Command to trigger the addition of a new trainee.

        [SetsRequiredMembers]
        public EnrollNewTraineeViewModel(Course course)
        {
            Course = course;
            AddTraineeCommand = new BtnClickAsyncRelayCommand(AddTraineeAsync);
        }

        public async Task AddTraineeAsync()
        {
            var trainee = new Trainee { Name = Name, Email = Email };

            try
            {
                await _traineeRepository.EnrollTraineeAsync(trainee, Course.Id);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving trainee: {ex}");
            }
        }
    }
}
