using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Trainees
{
    internal class CourseSummaryViewModel : ObservableObjectBase
    {
        private Course? _course;
        private string? _traineeCount;

        public Course Course
        {
            get { return _course!; }
            set
            {
                _course = value;
                if(value != null)
                {
                    TraineeCount = string.Format(Strings.CourseTraineeCount, value?.Trainees.Count.ToString()!);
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

        public CourseSummaryViewModel(Course course)
        {
            Course = course;
        }
    }
}
