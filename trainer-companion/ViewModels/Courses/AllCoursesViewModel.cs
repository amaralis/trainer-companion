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
        private int? _selectedCourseId;
        public ObservableCollection<Course> Courses { get; } = new();
        public Action<int>? NewCourseSelected { get; set; }
        private Course? _selectedCourse;

        public Course SelectedCourse
        {
            get { return _selectedCourse!; }
            set
            {
                _selectedCourse = value;
                SelectedCourseId = _selectedCourse.Id;
            }
        }


        private int? SelectedCourseId
        {
            get { return _selectedCourseId!; }
            set
            {
                if (value != _selectedCourseId)
                {
                    _selectedCourseId = value;

                    if (_selectedCourseId is int scId)
                    {
                        NewCourseSelected?.Invoke(scId);
                    }

                    OnPropertyChanged();
                }
            }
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

                    //if (c.Id == SelectedCourseId)
                    //{
                    //    SelectedCourse = c;
                    //}
                }

                //if (SelectedCourseId == null && Courses.Count > 0) // TODO: Handle empty list
                //{
                //    SelectedCourse = Courses[0];
                //}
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
