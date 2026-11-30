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
