using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.dto;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;
using trainer_companion.Repositories.Institutions;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Courses
{
    internal class CreateCourseViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new(); // Repository for managing course data.
        private readonly InstitutionRepository _institutionRepository = new(); // Repository for managing institution data.
        public string Name { get; set; } = String.Empty; // The name of the course to be created.
        public required Institution Institution { get; set; }
        public ICommand AddCourseCommand { get; } // Command to add a new course.
        public Course.Types Type { get; set; } = Course.Types.Online; // The type of the course to be created (e.g., online, in-person, mixed).
        public IEnumerable<ComboboxItem<Course.Types>> PossibleCourseTypes { get; } = new List<ComboboxItem<Course.Types>>
        {
            new(Course.Types.Online, Strings.InputPrompt_CourseType_Online),
            new(Course.Types.InPerson, Strings.InputPrompt_CourseType_InPerson),
            new(Course.Types.Hybrid, Strings.InputPrompt_CourseType_Hybrid)
        };

        /// <summary>
        /// Courses can only be created within an <see cref="Institution"/>
        /// </summary>
        /// <param name="institution"></param>
        public CreateCourseViewModel(Institution institution)
        {
            Institution = institution;
            AddCourseCommand = new BtnClickRelayCommand(AddCourseAsync);
        }
        
        private async Task AddCourseAsync()
        {
            Course c = new() { Name = Name, Type = Type, InstitutionId = Institution.Id };

            try
            {
                await _courseRepository.SaveCourseAsync(c);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving course: {ex}");
            }
        }
    }
}
