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
        private readonly CourseRepository _courseRepository = new();
        private int _courseId;
        private string _name = string.Empty;
        private string _email = string.Empty;
        public ICommand EnrollTraineeCommand { get; }
        public ICommand CancelEnrollTraineeCommand { get; }
        public Action NewTraineeEnrolled;
        public Action CancelEnrollTrainee;

        public string Name
        {
            get { return _name; }
            set
            {
                _name = value;
                OnPropertyChanged();
            }
        }
        public string Email
        {
            get { return _email; }
            set
            {
                _email = value;
                OnPropertyChanged();
            }
        }


        public EnrollNewTraineeViewModel(int courseId)
        {
            _courseId = courseId;
            EnrollTraineeCommand = new BtnClickAsyncRelayCommand(OnEnrollTrainee);
            CancelEnrollTraineeCommand = new BtnClickNoArgsRelayCommand(OnCancelEnrollTrainee);
        }

        public async Task OnEnrollTrainee()
        {
            var trainee = new Trainee { Name = Name, Email = Email };

            try
            {
                await _courseRepository.EnrollNewTraineeAsync(trainee, _courseId);
                NewTraineeEnrolled?.Invoke();
                Name = string.Empty;
                Email = string.Empty;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving trainee: {ex}");
            }
        }

        public void OnCancelEnrollTrainee()
        {
            CancelEnrollTrainee?.Invoke();
        }
    }
}
