using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.dto;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Trainees
{
    internal class CreateCourseViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new(); // Repository for managing _course data.
        public string Name { get; set; } = String.Empty; // The name of the _course to be created.
        public required Institution Institution { get; set; }
        public ICommand AddCourseCommand { get; } // Command to add a new _course.
        public ICommand CancelAddCourseCommand { get; }
        public Course.Types Type { get; set; } = Course.Types.Online; // The type of the _course to be created (e.g., online, in-person, mixed).
        public IEnumerable<ComboboxItem<Course.Types>> PossibleCourseTypes { get; } = new List<ComboboxItem<Course.Types>>
        {
            new(Course.Types.Online, Strings.CourseType_Online),
            new(Course.Types.InPerson, Strings.CourseType_InPerson),
            new(Course.Types.Hybrid, Strings.CourseType_Hybrid)
        };
        public event Action<Course>? CourseAdded;
        public event Action? CourseAddCancelled;

        /// <summary>
        /// Trainees can only be created within an <see cref="Institution"/>
        /// </summary>
        /// <param name="institution"></param>
        [SetsRequiredMembers]
        public CreateCourseViewModel(Institution institution)
        {
            Institution = institution;
            AddCourseCommand = new BtnClickAsyncRelayCommand(AddCourseAsync);
            CancelAddCourseCommand = new BtnClickNoArgsRelayCommand(CancelAddCourse);
        }

        public void OnCourseAdded(Course c)
        {
            CourseAdded?.Invoke(c);
        }
        
        private async Task AddCourseAsync()
        {
            Course c = new() { Name = Name, Type = Type, InstitutionId = Institution.Id };

            try
            {
                Course newCourse = await _courseRepository.SaveCourseAsync(c);
                OnCourseAdded(newCourse);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving _course: {ex}");
            }
        }

        private void CancelAddCourse()
        {
            CourseAddCancelled?.Invoke();
        }
    }
}
