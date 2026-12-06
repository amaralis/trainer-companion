using trainer_companion.Models;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseDetailsViewModel
    {
        public Course Course { get; }

        public CourseDetailsViewModel(Course course)
        {
            Course = course;
        }
    }
}
