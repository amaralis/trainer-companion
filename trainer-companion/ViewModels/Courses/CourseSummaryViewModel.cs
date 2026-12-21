using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseSummaryViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private readonly CourseRepository _courseRepository = new();
        private CourseSummaryData _courseSummaryData;
        private readonly int _courseId;
        public CourseSummaryData CourseSummaryData
        {
            get { return _courseSummaryData!; }
            set
            {
                _courseSummaryData = value;
                OnPropertyChanged();
            }
        }
        
        public CourseSummaryViewModel(int courseId)
        {
            _courseId = courseId;
        }

        public async Task InitializeAsync()
        {
            IsLoading = true;

            try
            {
                CourseSummaryData = await _courseRepository.GetSummaryDataAsync(_courseId);
            }
            catch(Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching course with id {_courseId}: {ex}");
            }
            
            IsLoading = true;
        }
    }
}
