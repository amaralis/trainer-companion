using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Courses
{
    internal class CourseOverviewViewModel : ObservableObjectBase
    {
        private readonly CourseRepository _courseRepository = new();
        private CourseOverviewData? _courseOverviewData;
        private int _courseId;
        private string? _traineeCountDisplay;
        public string TraineeCountDisplay
        {
            get { return _traineeCountDisplay!; }
            set
            {
                _traineeCountDisplay = string.Format(Strings.CourseTraineeCount, value.ToString());
                OnPropertyChanged();
            }
        }

        public CourseOverviewData CourseOverviewData
        {
            get { return _courseOverviewData!; }
            set
            {
                _courseOverviewData = value;

                if (value != null)
                {
                    _courseId = value.Course.Id;
                    TraineeCountDisplay = value.TraineeCount.ToString();
                }

                OnPropertyChanged();
            }
        }

        public CourseOverviewViewModel(int courseId)
        {
            _courseId = courseId;
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                CourseOverviewData cod = await _courseRepository.GetOverviewDataAsync(_courseId);

                if (cod == null)
                {
                    Trace.WriteLine($"Could not find course with id {_courseId}.");
                }
                else
                {
                    CourseOverviewData = cod;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching course with id {_courseId}: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task UpdateAsync()
        {
            try
            {
                IsLoading = true;
                CourseOverviewData cod = await _courseRepository.GetOverviewDataAsync(_courseId);

                if (cod == null)
                {
                    Trace.WriteLine($"Could not find course with id {_courseId}.");
                }
                else
                {
                    CourseOverviewData = cod;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching course with id {_courseId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
