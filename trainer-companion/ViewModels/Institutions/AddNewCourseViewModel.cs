using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class AddNewCourseViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new();
        private int _institutionId;
        private string? _courseName;
        public ICommand AddCourseCommand { get; }
        public ICommand CancelAddCourseCommand { get; }
        public Action? NewCourseAdded;
        public Action? CancelAddCourse;
        private Course.Types _courseType;

        public Course.Types CourseType
        {
            get { return _courseType; }
            set { _courseType = value; }
        }

        public string CourseName
        {
            get { return _courseName!; }
            set { _courseName = value; }
        }

        public AddNewCourseViewModel(int institutionId)
        {
            _institutionId = institutionId;
            AddCourseCommand = new BtnClickAsyncRelayCommand(OnAddCourse);
            CancelAddCourseCommand = new BtnClickNoArgsRelayCommand(OnCancelAddCourse);
        }

        public async Task OnAddCourse()
        {
            try
            {
                IsLoading = true;
                var course = new Course { InstitutionId = _institutionId, Name = CourseName, Type = CourseType };
                await _courseRepository.SaveAsync(course);
                NewCourseAdded?.Invoke();
                CourseName = string.Empty;
                CourseType = Course.Types.Online; // Default value
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error saving course: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void OnCancelAddCourse()
        {
            CancelAddCourse?.Invoke();
        }
    }
}
