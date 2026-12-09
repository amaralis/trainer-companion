using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseSummaryViewModel : ObservableObjectBase
    {
        public Course Course { get; }
        public string TraineeCount => string.Format(Strings.CourseTraineeCount, Course.Trainees.Count);

        public CourseSummaryViewModel(Course course)
        {
            Course = course;
        }
    }
}
