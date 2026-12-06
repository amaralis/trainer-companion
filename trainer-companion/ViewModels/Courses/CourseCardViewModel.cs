using System.Diagnostics.CodeAnalysis;
using trainer_companion.Models;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseCardViewModel
    {
        public Course Course { get; }

        [SetsRequiredMembers]
        public CourseCardViewModel(Course course)
        {
            Course = course;
        }
    }
}
