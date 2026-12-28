using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Trainees;

namespace trainer_companion.ViewModels.Trainees
{
    internal class CourseTraineesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private TraineeRepository _traineeRepository = new();
        private readonly int _courseId;
        public ObservableCollection<Trainee> Trainees { get; set; }

        public CourseTraineesViewModel(int courseId)
        {
            _courseId = courseId;
            Trainees = new();
        }

        public async Task InitializeAsync()
        {
            await GetTraineesByCourseIdAsync(_courseId);
        }

        public async Task GetTraineesByCourseIdAsync(int courseId)
        {
            try
            {
                IsLoading = true;
                List<Trainee> trainees = await _traineeRepository.GetByCourseIdAsync(courseId);
                Trainees.Clear();

                foreach (Trainee t in trainees)
                {
                    Trainees.Add(t);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainees for course with id {courseId}:\n{ex}");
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
                List<Trainee> trainees = await _traineeRepository.GetByCourseIdAsync(_courseId);
                Trainees.Clear();

                foreach (Trainee t in trainees)
                {
                    Trainees.Add(t);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainees for course with id {_courseId}: {ex}");
            }
            finally{
                IsLoading = false;
            }
        }
    }
}
