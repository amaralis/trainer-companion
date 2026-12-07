using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel : ObservableObjectBase
    {
        public required Institution Institution { get; set; }
        public ICommand AddCourseCommand { get; private set; }
        public required ObservableCollection<CourseCardViewModel> CourseCards { get; set; }
        public CreateCourseViewModel CreateCourseViewModel { get; private set; }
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
        public InstitutionDetailsViewModel(Institution i)
        {
            Institution = i;
            CourseCards = new ObservableCollection<CourseCardViewModel>(i.Courses.Select(c => new CourseCardViewModel(c)));
            CreateCourseViewModel = new CreateCourseViewModel(i);
            
            foreach (CourseCardViewModel cc in CourseCards)
            {
                cc.CourseDeleted += OnCourseDeleted;
            }

            AddCourseCommand = new BtnClickNoArgsRelayCommand(AddCourse);
        }

        private void OnCourseDeleted(CourseCardViewModel ccvm)
        {
            CourseCards.Remove(ccvm);
        }

        private async void AddCourse()
        {
            IsAddingCourse = true;
        }
    }
}
