using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    internal class AllCoursesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private CourseRepository _courseRepository = new CourseRepository();
        public ObservableCollection<Course> Courses { get; } = new();
        private int? _selectedCourseId;
        private Course? _selectedCourse = null;
        public Action<Course>? NewCourseSelected { get; set; }

        public Course SelectedCourse
        {
            get { return _selectedCourse!; }
            set
            {
                _selectedCourse = value;
                NewCourseSelected?.Invoke(value);
                OnPropertyChanged();
            }
        }


        public int? SelectedCourseId
        {
            get { return _selectedCourseId!; }
            set
            {
                _selectedCourseId = value;
                OnPropertyChanged();
            }
        }

        public AllCoursesViewModel(int? cId)
        {
            if (cId != null) SelectedCourseId = cId;
        }

        public async Task InitializeAsync()
        {
            Courses.Clear();
            IsLoading = true;

            try
            {
                var courses = await _courseRepository.GetAllCoursesAsync();

                foreach (Course c in courses)
                {
                    Courses.Add(c);

                    if (c.Id == SelectedCourseId)
                    {
                        SelectedCourse = c;
                    }
                }

            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
