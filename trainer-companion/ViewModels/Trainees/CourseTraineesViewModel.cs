using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    internal class CourseTraineesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private TraineeRepository _traineeRepository = new();
        private int _courseId;
        public ObservableCollection<Trainee> Trainees = new();

        public int CourseId
        {
            get { return _courseId; }
            set { _courseId = value; }
        }

        public CourseTraineesViewModel(int courseId)
        {
            CourseId = courseId;
        }

        public async Task InitializeAsync()
        {
            await GetTraineesByCourseIdAsync(CourseId);
        }

        public async Task GetTraineesByCourseIdAsync(int courseId)
        {
            Trainees.Clear();
            IsLoading = true;

            try
            {
                List<Trainee> trainees = await _traineeRepository.GetByCourseIdAsync(courseId);

                foreach (Trainee t in trainees)
                {
                    Trainees.Add(t);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainees for course with id {courseId}: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

    }
}
