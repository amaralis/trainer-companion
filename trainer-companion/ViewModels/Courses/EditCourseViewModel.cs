using System.Diagnostics.CodeAnalysis;
using trainer_companion.dto;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Courses
{
    internal class EditCourseViewModel : ObservableObjectBase
    {
		private Course? course;
		public string Title => string.Format(Strings.InputPrompt_EditCourse, Course.Name);
        public IEnumerable<ComboboxItem<Course.Types>> PossibleCourseTypes { get; } = new List<ComboboxItem<Course.Types>>
        {
            new(Course.Types.Online, Strings.CourseType_Online),
            new(Course.Types.InPerson, Strings.CourseType_InPerson),
            new(Course.Types.Hybrid, Strings.CourseType_Hybrid)
        };

        public required Course Course
		{
			get { return course!; }
			set { course = value; }
		}

        [SetsRequiredMembers]
		public EditCourseViewModel(Course course)
        {
            Course = course;
        }

    }
}
