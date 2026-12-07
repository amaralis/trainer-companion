using System.Windows.Input;
using trainer_companion.dto;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Resources.Strings;
using trainer_companion.Commands;
using trainer_companion.Repositories.Courses;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace trainer_companion.ViewModels.Courses
{
    /// <summary>
    /// Provides properties and commands for editing a course.
    /// </summary>
    /// <remarks>
    /// Raises the CourseUpdated event when the course is successfully updated.
    /// </remarks>
    internal class EditCourseViewModel : ObservableObjectBase
    {
		private Course? course;
		public string Title => string.Format(Strings.InputPrompt_EditCourse, Course.Name);
        private string? _newName;
        private Course.Types _newType;
        public EventHandler<Course>? CourseUpdated;
        public EventHandler? EditCancelled;
        public ICommand EditCourseCommand { get; set; }
        public ICommand CancelEditCommand { get; set; }
        public IEnumerable<ComboboxItem<Course.Types>> PossibleCourseTypes { get; } = new List<ComboboxItem<Course.Types>>
        {
            new(Course.Types.Online, Strings.CourseType_Online),
            new(Course.Types.InPerson, Strings.CourseType_InPerson),
            new(Course.Types.Hybrid, Strings.CourseType_Hybrid)
        };
        public string NewName
        {
            get { return _newName!; }
            set {
                _newName = value;
                OnPropertyChanged();
            }
        }
        public Course.Types NewType
        {
            get { return _newType; }
            set {
                _newType = value;
                OnPropertyChanged();
            }
        }
        public Course Course
		{
			get { return course!; }
			set { course = value; }
		}

		public EditCourseViewModel(Course course)
        {
            Course = course;
            NewName = course.Name;
            NewType = course.Type;
            EditCourseCommand = new BtnClickAsyncRelayCommand(UpdateCourseAsync);
            CancelEditCommand = new BtnClickNoArgsRelayCommand(CancelEdit);
        }

        public void OnCourseUpdated(object? sender, Course updatedCourse)
        {
            NewName = updatedCourse.Name;
            NewType = updatedCourse.Type;
            
            CourseUpdated?.Invoke(this, updatedCourse);
        }

        public void OnEditCancelled(object? sender, EventArgs e)
        {
            EditCancelled?.Invoke(this, EventArgs.Empty);
        }

        private void CancelEdit()
        {
            OnCourseUpdated(this, Course);
        }

        private async Task UpdateCourseAsync()
        {
            CourseRepository cr = new CourseRepository();

            try
            {
                Course updatedCourse = await cr.UpdateCourseAsync(Course.Id, NewName, NewType);
                OnCourseUpdated(this, updatedCourse);
            }
            catch(Exception ex)
            {
                Trace.WriteLine($"Error updating course: {ex}");
            }
        }
    }
}
