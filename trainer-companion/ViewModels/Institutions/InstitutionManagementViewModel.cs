using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionManagementViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private CourseOverviewViewModel? _courseOverviewViewModel;
        private AddNewCourseViewModel? _addNewCourseViewModel;
        private InstitutionCoursesViewModel _institutionCoursesViewModel;
        private bool _isCoursesTabSelected;
        private bool _isOverviewTabSelected;
        private int _courseId;
        private bool _isAddingCourse;
        public ICommand ViewAllCoursesCommand { get; private set; }
        public ICommand AddCourseCommand { get; private set; }
        public Action ViewAllCoursesClicked { get; set; }

        public InstitutionCoursesViewModel InstitutionCoursesViewModel
        {
            get { return _institutionCoursesViewModel; }
            set
            {
                _institutionCoursesViewModel = value;
                OnPropertyChanged();
            }
        }

        public AddNewCourseViewModel AddNewCourseViewModel
        {
            get { return _addNewCourseViewModel!; }
            set
            {
                _addNewCourseViewModel = value;
                OnPropertyChanged();
            }
        }

        public bool IsAddingCourse
        {
            get { return _isAddingCourse; }
            set
            {
                _isAddingCourse = value;
                OnPropertyChanged();
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
        public bool IsOverviewTabSelected
        {
            get { return _isOverviewTabSelected; }
            set
            {
                _isOverviewTabSelected = value;

                if (value)
                {
                    OnOverviewTabSelected();
                }
            }
        }

        /// <summary>
        /// This is referenced on the WPF side.
        /// </summary>
        public bool IsCoursesTabSelected
        {
            get { return _isCoursesTabSelected; }
            set
            {
                _isCoursesTabSelected = value;
                if (value)
                {
                    OnCoursesTabSelected();
                }
            }
        }

        public CourseOverviewViewModel CourseOverviewViewModel
        {
            get { return _courseOverviewViewModel!; }
            set
            {
                _courseOverviewViewModel = value;
                OnPropertyChanged();
            }
        }

        public InstitutionManagementViewModel(int courseId)
        {
            _courseId = courseId;

            InstitutionCoursesViewModel = new(courseId);
            _ = InstitutionCoursesViewModel.InitializeAsync();

            CourseOverviewViewModel = new CourseOverviewViewModel(courseId);
            _ = CourseOverviewViewModel.InitializeAsync();

            AddNewCourseViewModel = new(courseId);
            AddNewCourseViewModel.NewCourseAdded += OnNewCourseAdded;
            AddNewCourseViewModel.CancelAddCourse += OnCancelAddCourse;

            ViewAllCoursesCommand = new BtnClickNoArgsRelayCommand(OnViewAllCoursesClicked);
            AddCourseCommand = new BtnClickNoArgsRelayCommand(OnAddCourseClicked);
        }

        public async Task InitializeChildrenAsync()
        {
            await CourseOverviewViewModel.InitializeAsync();
        }

        private void OnViewAllCoursesClicked()
        {
            ViewAllCoursesClicked?.Invoke();
        }

        public async void OnCoursesTabSelected()
        {
            await InstitutionCoursesViewModel.UpdateAsync();
        }

        public async void OnOverviewTabSelected()
        {
            await CourseOverviewViewModel.UpdateAsync();
        }

        private void OnAddCourseClicked()
        {
            AddNewCourseViewModel = new(_courseId);
            AddNewCourseViewModel.NewCourseAdded += OnNewCourseAdded;
            AddNewCourseViewModel.CancelAddCourse += OnCancelAddCourse;
            IsAddingCourse = true;
        }

        private async void OnNewCourseAdded()
        {
            try
            {
                await InstitutionCoursesViewModel.UpdateAsync();
                await CourseOverviewViewModel.UpdateAsync();
                IsAddingCourse = false;
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error updating courses or course overview data after addition for course with id {_courseId}:\n{ex}");
            }
        }

        private void OnCancelAddCourse()
        {
            IsAddingCourse = false;
        }
    }
}
