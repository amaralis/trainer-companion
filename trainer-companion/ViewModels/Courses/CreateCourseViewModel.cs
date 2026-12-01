using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;
using trainer_companion.Repositories.Institutions;

namespace trainer_companion.ViewModels.Courses
{
    internal class CreateCourseViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new(); // Repository for managing course data.
        private readonly InstitutionRepository _institutionRepository = new(); // Repository for managing institution data.
        public string Name { get; set; } = String.Empty; // The name of the course to be created.
        public Models.Type Type { get; set; } = Models.Type.Online; // The type of the course to be created (e.g., online, in-person, mixed).
        public ICommand AddCourseCommand { get; } // Command to add a new course.
        public Institution Institution { get; private set; }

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
            Course c = new() { Name = Name, Type = Type };

            try
            {
                await _courseRepository.SaveCourseAsync(c);
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving course: {ex.Message}");
            }
        }
    }
}
