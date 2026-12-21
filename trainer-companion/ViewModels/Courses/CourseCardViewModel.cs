using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.Repositories.Courses;
using trainer_companion.ViewModels.Workspaces;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseCardViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private CourseRepository _courseRepository = new CourseRepository();
        private CourseSummaryViewModel _courseSummaryViewModel;
        private ObservableObjectBase? _currentPane;
        private Course? _course;
        private bool isNotEditing = true;        
        public EditCourseViewModel EditCourseViewModel { get; private set; }
        public event EventHandler<Course>? CourseUpdated;
        public event Action<CourseCardViewModel>? CourseDeleted;

        public CourseSummaryViewModel CourseSummaryViewModel
        {
            get { return _courseSummaryViewModel; }
            set
            {
                _courseSummaryViewModel = value;
                OnPropertyChanged();
            }
        }

        public Course Course
        {
            get { return _course!; }
            set
            {
                _course = value;
                OnPropertyChanged();
            }
        }

        public ObservableObjectBase CurrentPane
        {
            get { return _currentPane!; }
            set
            {
                _currentPane = value;
                OnPropertyChanged();
            }
        }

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

            CourseSummaryViewModel = new CourseSummaryViewModel(course.Id);
            EditCourseViewModel = new EditCourseViewModel(course);

            CurrentPane = CourseSummaryViewModel;
        }

        public void OnCourseUpdated(object? sender, Course updatedCourse)
        {
            Course = updatedCourse;
            CurrentPane = new CourseSummaryViewModel(updatedCourse.Id);
            IsNotEditing = true;
        }

        public void OnCourseDeleted()
        {
            CourseDeleted?.Invoke(this);
        }

        public void OnEditCancelled(object? sender, Course c)
        {
            CurrentPane = new CourseSummaryViewModel(c.Id); // Prevents stale data from multiple edits of the same course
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
                await _courseRepository.DeleteAsync(course);
                OnCourseDeleted();
            }
            catch(Exception ex)
            {
                Trace.WriteLine($"Error deleting _course: {ex}");
            }
        }

        private async void GoToCourse(Course c)
        {
            await _navigator.GoToAsync(new WorkspaceCoursesViewModel(_navigator, c.Id));
        }

        public async Task InitializeChildrenAsync()
        {
            await CourseSummaryViewModel.InitializeAsync();
        }
    }
}
