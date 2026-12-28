using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    internal class AllCoursesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private CourseRepository _courseRepository = new CourseRepository();
        private CourseListItemData? _selectedCourse;
        private int? _selectedCourseId; // Referenced by WPF
        public ObservableCollection<CourseListItemData> Courses { get; } = new();
        public Action<int>? NewCourseSelected { get; set; }

        public CourseListItemData SelectedCourse
        {
            get { return _selectedCourse!; }
            set
            {
                _selectedCourse = value;
                if (value is CourseListItemData clid)
                {
                    NewCourseSelected?.Invoke(clid.Id);

                }
            }
        }

        public async Task InitializeAsync()
        {
            IsLoading = true;

            try
            {
                List<CourseListItemData> courses = await _courseRepository.GetListItemDataAsync();
                Courses.Clear();

                foreach (CourseListItemData clid in courses)
                {
                    Courses.Add(clid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
