using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Workspaces
{
    internal class WorkspaceCoursesViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        private ObservableObjectBase? _currentPane;

        public ObservableObjectBase CurrentPane
        {
            get { return _currentPane!; }
            set
            {
                _currentPane = value;
                if (value is CourseManagementViewModel covm)
                {
                    covm.ViewAllCoursesClicked += OnViewAllCoursesClicked;
                }
                else if(value is AllCoursesViewModel acvm)
                {
                    acvm.NewCourseSelected += OnNewCourseSelected;
                }
                OnPropertyChanged();
            }
        }
        private int _selectedTabIndex;

        public int SelectedTabIndex
        {
            get { return _selectedTabIndex; }
            set
            {
                if (_selectedTabIndex == value)
                {
                    return;
                }

                _selectedTabIndex = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This workspace always displays either the courses list pane, or a single course management pane.
        /// </summary>
        /// <param name="n"></param>
        /// <param name="courseId"></param>
        public WorkspaceCoursesViewModel(Navigator n, int? courseId)
        {
            _navigator = n;

            if (courseId is int cId)
            {
                CurrentPane = new CourseManagementViewModel(cId);
            }
            else
            {
                CurrentPane = new AllCoursesViewModel();
            }
        }

        private async void OnNewCourseSelected(int courseId) // A new course can only be selected from the all courses list. Always instantiate new viewmodel when switching views or tabs.
        {
            CurrentPane = new CourseManagementViewModel(courseId);
            await ((CourseManagementViewModel)CurrentPane).InitializeChildrenAsync();
        }

        /// <summary>
        /// This workspace will always display either the courses list, or the course overview tab when navigated to.
        /// </summary>
        /// <returns></returns>
        public async Task InitializeChildrenAsync()
        {
            if (CurrentPane is AllCoursesViewModel acvm)
            {
                await acvm.InitializeAsync();
            }
            else if (CurrentPane is CourseManagementViewModel csvm)
            {
                await csvm.InitializeChildrenAsync();
            }
        }

        private async void OnViewAllCoursesClicked()
        {
            CurrentPane = new AllCoursesViewModel();
            await ((AllCoursesViewModel)CurrentPane).InitializeAsync();
        }
    }
}
