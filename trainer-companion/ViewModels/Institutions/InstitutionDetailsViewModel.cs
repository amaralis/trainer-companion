using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.ViewModels.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel : ObservableObjectBase
    {
        public required Institution Institution { get; set; }
        public required ObservableCollection<CourseCardViewModel> CourseCards { get; set; }

        [SetsRequiredMembers]
        public InstitutionDetailsViewModel(Institution i)
        {
            Institution = i;
            CourseCards = new ObservableCollection<CourseCardViewModel>(i.Courses.Select(c => new CourseCardViewModel(c)));
            foreach (CourseCardViewModel cc in CourseCards)
            {
                cc.CourseDeleted += OnCourseDeleted;
            }
        }

        private void OnCourseDeleted(CourseCardViewModel ccvm)
        {
            CourseCards.Remove(ccvm);
        }
    }
}
