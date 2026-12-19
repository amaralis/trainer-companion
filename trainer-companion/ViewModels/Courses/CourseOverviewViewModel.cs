using System.Diagnostics;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseOverviewViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new();
        private Course? _course;
        private string? _traineeCount;
        private int _courseId;
        public Course Course
        {
            get { return _course!; }
            set
            {
                _course = value;
                if (value != null)
                {
                    _courseId = value.Id;
                    TraineeCount = string.Format(Strings.CourseTraineeCount, value?.Trainees.Count.ToString());
                }
                OnPropertyChanged();
            }
        }
        public string TraineeCount
        {
            get { return _traineeCount!; }
            set
            {
                _traineeCount = value;
                OnPropertyChanged();
            }
        }

        public CourseOverviewViewModel(int courseId)
        {
            _courseId = courseId;
        }

        public async Task InitializeAsync()
        {
            IsLoading = true;

            try
            {
                Course? c = await _courseRepository.GetCourseByIdWithTraineesAsync(_courseId);

                if (c == null)
                {
                    Trace.WriteLine($"Could not find course with id {_courseId}.");
                }
                else
                {
                    Course = c;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching course with id {_courseId}: {ex}");
            }

            IsLoading = false;
        }
    }
}
