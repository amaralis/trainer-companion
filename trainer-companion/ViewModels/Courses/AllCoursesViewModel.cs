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
        private int? _selectedCourseId;
        public ObservableCollection<CourseListItemData> Courses { get; } = new();
        public Action<int>? NewCourseSelected { get; set; }

        public CourseListItemData SelectedCourse
        {
            get { return _selectedCourse!; }
            set
            {
                _selectedCourse = value;
                //SelectedCourseId = _selectedCourse.Id;
                if (value is CourseListItemData clid)
                {
                    NewCourseSelected?.Invoke(clid.Id);

                }
            }
        }

        //private int? SelectedCourseId
        //{
        //    get { return _selectedCourseId!; }
        //    set
        //    {
        //        if (value != _selectedCourseId)
        //        {
        //            _selectedCourseId = value;

        //            if (_selectedCourseId is int scId)
        //            {
        //                NewCourseSelected?.Invoke(scId);
        //            }

        //            OnPropertyChanged();
        //        }
        //    }
        //}

        public async Task InitializeAsync()
        {
            Courses.Clear();
            IsLoading = true;

            try
            {
                List<CourseListItemData> courses = await _courseRepository.GetListItemDataAsync();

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
