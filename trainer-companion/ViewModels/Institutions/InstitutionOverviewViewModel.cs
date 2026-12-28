using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Institutions;
using trainer_companion.Resources.Strings;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionOverviewViewModel : ObservableObjectBase
    {
        private readonly InstitutionRepository _institutionRepository = new();
        private InstitutionOverviewData? _institutionOverviewData;
        private int _institutionId;
        private string? _courseCountDisplay;
        public string CourseCountDisplay
        {
            get { return _courseCountDisplay!; }
            set
            {
                _courseCountDisplay = string.Format(Strings.InstitutionCourseCount, value.ToString());
                OnPropertyChanged();
            }
        }

        public InstitutionOverviewData InstitutionOverviewData
        {
            get { return _institutionOverviewData!; }
            set
            {
                _institutionOverviewData = value;

                if (value != null)
                {
                    _institutionId = value.Institution.Id;
                    CourseCountDisplay = value.CourseCount.ToString();
                }

                OnPropertyChanged();
            }
        }

        public InstitutionOverviewViewModel(int institutionId)
        {
            _institutionId = institutionId;
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                InstitutionOverviewData iod = await _institutionRepository.GetOverviewDataAsync(_institutionId);

                if (iod == null)
                {
                    Trace.WriteLine($"Could not find institution with id {_institutionId}.");
                }
                else
                {
                    InstitutionOverviewData = iod;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching institution with id {_institutionId}: {ex}");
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
                InstitutionOverviewData iod = await _institutionRepository.GetOverviewDataAsync(_institutionId);

                if (iod == null)
                {
                    Trace.WriteLine($"Could not find institution with id {_institutionId}.");
                }
                else
                {
                    InstitutionOverviewData = iod;
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching institution with id {_institutionId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
