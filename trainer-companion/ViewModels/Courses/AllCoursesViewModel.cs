using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Trainees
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
                if (value.Id != SelectedCourseId)
                {
                    SelectedCourseId = value.Id;
                }
                NewCourseSelected?.Invoke(value);
                OnPropertyChanged();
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
                    if (Courses.Count > 0)
                    {
                        SelectedCourse = Courses.Single(c => c.Id == value);
                    }
                    OnPropertyChanged();
                }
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

                if (SelectedCourseId == null && Courses.Count > 0) // TODO: Handle empty list
                {
                    SelectedCourse = Courses[0];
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
