using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    class EnrollNewTraineeViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new(); // Repository for managing trainee data.
        private int _courseId;
        public string Name { get; set; } = String.Empty; // The name of the trainee to be created.
        public string Email { get; set; } = String.Empty; // The email address of the trainee to be created.
        public ICommand AddTraineeCommand { get; } // Command to trigger the addition of a new trainee.

        [SetsRequiredMembers]
        public EnrollNewTraineeViewModel(int courseId)
        {
            _courseId = courseId;
            AddTraineeCommand = new BtnClickAsyncRelayCommand(EnrollNewTraineeAsync);
        }

        public async Task EnrollNewTraineeAsync()
        {
            var trainee = new Trainee { Name = Name, Email = Email };

            try
            {
                await _courseRepository.EnrollNewTraineeAsync(trainee, _courseId);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving trainee: {ex}");
            }
        }
    }
}
