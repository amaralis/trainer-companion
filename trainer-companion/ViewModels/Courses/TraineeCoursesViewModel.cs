using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    internal class TraineeCoursesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private CourseRepository _courseRepository = new();
        private int _traineeId;
        public ObservableCollection<TraineeCoursesListItemData> Courses { get; set; }


        public int TraineeId
        {
            get { return _traineeId; }
            set { _traineeId = value; }
        }

        public TraineeCoursesViewModel(int traineeId)
        {
            TraineeId = traineeId;
            Courses = new();
        }

        public async Task InitializeAsync()
        {
            await GetCoursesByTraineeIdAsync(TraineeId);
        }

        public async Task GetCoursesByTraineeIdAsync(int traineeId)
        {
            Courses.Clear();
            IsLoading = true;

            try
            {
                List<TraineeCoursesListItemData> courses = await _courseRepository.GetByTraineeIdAsync(traineeId);

                foreach (TraineeCoursesListItemData tclid in courses)
                {
                    Courses.Add(tclid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses for trainee with id {traineeId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task UpdateCourses()
        {
            Courses.Clear();
            IsLoading = true;

            try
            {
                List<TraineeCoursesListItemData> courses = await _courseRepository.GetByTraineeIdAsync(_traineeId);

                foreach (TraineeCoursesListItemData tclid in courses)
                {
                    Courses.Add(tclid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses for trainee with id {_traineeId}:\n{ex}");
            }

            IsLoading = false;
        }
    }
}
