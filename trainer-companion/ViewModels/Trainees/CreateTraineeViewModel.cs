using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    class CreateTraineeViewModel
    {
        private readonly TraineeRepository _traineeRepository = new(); // Repository for managing trainee data.
        public string Name { get; set; } = String.Empty; // The name of the trainee to be created.
        public string Email { get; set; } = String.Empty; // The email address of the trainee to be created.
        public ICommand AddTraineeCommand { get; } // Command to trigger the addition of a new trainee.

        public CreateTraineeViewModel()
        {
            AddTraineeCommand = new BtnClickRelayCommand(AddTraineeAsync);
        }

        public async Task AddTraineeAsync()
        {
            var trainee = new Models.Trainee { Name = Name, Email = Email };
            try
            {
                await _traineeRepository.SaveTraineeAsync(trainee);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving trainee: {ex}");
            }
        }
    }
}
