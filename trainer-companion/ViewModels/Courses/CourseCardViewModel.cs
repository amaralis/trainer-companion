using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseCardViewModel : ObservableObjectBase
    {
        private readonly Navigator _navigator;
        private CourseRepository _courseRepository = new CourseRepository();
        public Course Course { get; private set; }
        public CourseSummaryViewModel CourseDetailsViewModel { get; }
        public EditCourseViewModel EditCourseViewModel { get; private set; }
        public event EventHandler<Course>? CourseUpdated;
        public event Action<CourseCardViewModel>? CourseDeleted;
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
        public ICommand GoToCourseCommand { get; }

        public CourseCardViewModel(Course course, Navigator n)
        {
            Course = course;
            _navigator = n;
            
            EditCourseCommand = new BtnClickRelayCommand<Course>(EditCourse);
            DeleteCourseCommand = new BtnClickRelayCommand<Course>(DeleteCourse);
            GoToCourseCommand = new BtnClickRelayCommand<Course>(GoToCourse);

            CourseDetailsViewModel = new CourseSummaryViewModel(course);
            EditCourseViewModel = new EditCourseViewModel(course);

            CurrentPane = CourseDetailsViewModel;
        }

        public void OnCourseUpdated(object? sender, Course updatedCourse)
        {
            Course = updatedCourse;
            CurrentPane = new CourseSummaryViewModel(updatedCourse);
            IsNotEditing = true;
        }

        public void OnCourseDeleted()
        {
            CourseDeleted?.Invoke(this);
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

        private async void DeleteCourse(Course course)
        {
            try
            {
                await _courseRepository.DeleteCourseAsync(course);
                OnCourseDeleted();
            }
            catch(Exception ex)
            {
                Trace.WriteLine($"Error deleting course: {ex}");
            }
        }

        private void GoToCourse(Course c)
        {
            //_navigator.GoToAsync(new WorkspaceCoursesViewModel(c, _navigator));
        }
    }
}
