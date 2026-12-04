using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel : ObservableObjectBase
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string? Address { get; set; }
        public required ObservableCollection<Course> Courses { get; set; }
        public ICommand EditCourseCommand { get; }
        public EventHandler<Course>? EditCourseRequested { get; set; }

        [SetsRequiredMembers]
        public InstitutionDetailsViewModel(Institution i)
        {
            Name = i.Name;
            Email = i.Email;
            Address = i.Address;
            Courses = i.Courses;
            EditCourseCommand = new BtnClickRelayCommand<Course>(RequestEditCourse);
        }

        public void RequestEditCourse(Course course)
        {
            EditCourseRequested?.Invoke(this, course);
        }
    }
}
