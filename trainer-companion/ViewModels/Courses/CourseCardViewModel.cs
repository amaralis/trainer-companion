using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseCardViewModel : ObservableObjectBase
    {
        public Course Course { get; private set; }
        public CourseDetailsViewModel CourseDetailsViewModel { get; }
        public EditCourseViewModel EditCourseViewModel { get; private set; }
        public event EventHandler<Course>? CourseUpdated;
        private ObservableObjectBase? _currentPane;
        public ObservableObjectBase CurrentPane
        {
            get { return _currentPane!; }
            set
            {
                _currentPane = value;
                OnPropertyChanged();
            }
        }
        private bool isNotEditing = true;

        public bool IsNotEditing
        {
            get { return isNotEditing; }
            private set {
                isNotEditing = value;
                OnPropertyChanged();
            }
        }

        public ICommand EditCourseCommand { get; }
        public ICommand DeleteCourseCommand { get; }

        public CourseCardViewModel(Course course)
        {
            Course = course;
            
            EditCourseCommand = new BtnClickRelayCommand<Course>(EditCourse);
            DeleteCourseCommand = new BtnClickRelayCommand<Course>(DeleteCourse);

            CourseDetailsViewModel = new CourseDetailsViewModel(course);
            EditCourseViewModel = new EditCourseViewModel(course);

            CurrentPane = CourseDetailsViewModel;
        }

        public void OnCourseUpdated(object? sender, Course updatedCourse)
        {
            Course = updatedCourse;
            CurrentPane = new CourseDetailsViewModel(updatedCourse);
            IsNotEditing = true;
        }

        public void OnEditCancelled(object? sender, EventArgs e)
        {
            CurrentPane = CourseDetailsViewModel;
            IsNotEditing = true;
        }

        private void EditCourse(Course course)
        {
            EditCourseViewModel = new EditCourseViewModel(course);
            EditCourseViewModel.CourseUpdated += OnCourseUpdated;
            EditCourseViewModel.EditCancelled += OnEditCancelled;
            IsNotEditing = false;
            CurrentPane = EditCourseViewModel;
        }

        private void DeleteCourse(Course course)
        {
        }
    }
}
