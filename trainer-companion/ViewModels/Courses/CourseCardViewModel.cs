using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseCardViewModel : ObservableObjectBase
    {
        public Course Course { get; }
        //private ObservableObjectBase _currentPane;

        //public ObservableObjectBase CurrentPane
        //{
        //    get { return _currentPane; }
        //    set
        //    {
        //        _currentPane = value;
        //        OnPropertyChanged();
        //    }
        //}

        public ICommand EditCourseCommand { get; }
        public ICommand DeleteCourseCommand { get; }

        public CourseCardViewModel(Course course)
        {
            Course = course;
            
            EditCourseCommand = new BtnClickRelayCommand<Course>(EditCourse);
            DeleteCourseCommand = new BtnClickRelayCommand<Course>(DeleteCourse);
            //CurrentPane = null; // This will be set to the appropriate pane when the user clicks edit or delete.
        }

        private void EditCourse(Course course)
        {
        }

        private void DeleteCourse(Course course)
        {
        }
    }
}
