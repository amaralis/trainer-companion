using trainer_companion.Models;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseDetailsViewModel : ObservableObjectBase
    {
        public Course Course { get; }

        public CourseDetailsViewModel(Course course)
        {
            Course = course;
        }
    }
}
