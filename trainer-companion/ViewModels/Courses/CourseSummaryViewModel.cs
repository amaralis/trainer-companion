using trainer_companion.Models;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseSummaryViewModel : ObservableObjectBase
    {
        public Course Course { get; }

        public CourseSummaryViewModel(Course course)
        {
            Course = course;
        }
    }
}
