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
        private int _courseId;
        private ObservableCollection<Trainee> _trainees;

        public ObservableCollection<Trainee> Trainees
        {
            get { return _trainees; }
            set
            {
                _trainees = value;
                OnPropertyChanged();
            }
        }


        public int CourseId
        {
            get { return _courseId; }
            set { _courseId = value; }
        }

        public CourseTraineesViewModel(int courseId)
        {
            CourseId = courseId;
            Trainees = new();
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

        public async Task UpdateTrainees()
        {
            Trainees.Clear();
            IsLoading = true;

            try
            {
                List<Trainee> trainees = await _traineeRepository.GetByCourseIdAsync(_courseId);

                foreach (Trainee t in trainees)
                {
                    Trainees.Add(t);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching trainees for course with id {_courseId}: {ex}");
            }

            IsLoading = false;
        }
    }
}
