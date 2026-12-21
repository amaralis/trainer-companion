using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Navigation;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel : ObservableObjectBase, IAsyncChildrenInitializable
    {
        private readonly Navigator _navigator;
        public required Institution Institution { get; set; }
        public ICommand AddCourseCommand { get; private set; }
        public required ObservableCollection<CourseCardViewModel> CourseCards { get; set; }
        private CreateCourseViewModel? _createCourseViewModel;
        public CreateCourseViewModel CreateCourseViewModel
        {
            get
            {
                return _createCourseViewModel!;
            }
            private set
            {
                _createCourseViewModel = value;
                OnPropertyChanged();
            }
        }
        private bool isAddingCourse = false;
        public bool IsAddingCourse
        {
            get { return isAddingCourse; }
            set
            {
                isAddingCourse = value;
                OnPropertyChanged();
            }
        }


        [SetsRequiredMembers]
        public InstitutionDetailsViewModel(Institution i, Navigator n)
        {
            _navigator = n;
            Institution = i;
            CourseCards = new ObservableCollection<CourseCardViewModel>(i.Courses.Select(c => new CourseCardViewModel(c, _navigator)));
            CreateCourseViewModel = GetNewCreateCourseViewModel();


            foreach (CourseCardViewModel ccvm in CourseCards)
            {
                ccvm.CourseDeleted += OnCourseDeleted;
            }

            AddCourseCommand = new BtnClickNoArgsRelayCommand(AddCourse);
        }

        private void OnCourseDeleted(CourseCardViewModel ccvm)
        {
            CourseCards.Remove(ccvm);
        }

        private void OnCourseAdded(Course c)
        {
            CourseCardViewModel ccvm = new CourseCardViewModel(c, _navigator);
            ccvm.CourseDeleted += OnCourseDeleted;
            CourseCards.Add(ccvm);

            CreateCourseViewModel = GetNewCreateCourseViewModel();
            IsAddingCourse = false;
        }

        private void OnCourseAddCancelled()
        {
            CreateCourseViewModel = GetNewCreateCourseViewModel();
            IsAddingCourse = false;
        }

        private async void AddCourse()
        {
            IsAddingCourse = true;
        }

        /// <summary>
        /// Instantiates a new view model and subscribes to its events.
        /// </summary>
        /// <returns>
        /// <see cref="CreateCourseViewModel"/>
        /// </returns>
        private CreateCourseViewModel GetNewCreateCourseViewModel()
        {
            CreateCourseViewModel ccvm = new CreateCourseViewModel(Institution);
            ccvm.CourseAdded += OnCourseAdded;
            ccvm.CourseAddCancelled += OnCourseAddCancelled;
            return ccvm;
        }

        public async Task InitializeChildrenAsync()
        {
            foreach (CourseCardViewModel ccvm in CourseCards)
            {
                await ccvm.InitializeChildrenAsync();
            }
        }
    }
}
