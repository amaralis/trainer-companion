using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Courses;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionCoursesViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private CourseRepository _courseRepository = new();
        private int _institutionId;
        public ObservableCollection<InstitutionCoursesListItemData> Courses { get; set; }


        public int InstitutionId
        {
            get { return _institutionId; }
            set { _institutionId = value; }
        }

        public InstitutionCoursesViewModel(int institutionId)
        {
            InstitutionId = institutionId;
            Courses = new();
        }

        public async Task InitializeAsync()
        {
            await GetCoursesByInstitutionIdAsync(InstitutionId);
        }

        public async Task GetCoursesByInstitutionIdAsync(int institutionId)
        {
            try
            {
                IsLoading = true;
                List<InstitutionCoursesListItemData> courses = await _courseRepository.GetByInstitutionIdAsync(institutionId);
                Courses.Clear();

                foreach (InstitutionCoursesListItemData iclid in courses)
                {
                    Courses.Add(iclid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses for institution with id {institutionId}:\n{ex}");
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
                List<InstitutionCoursesListItemData> courses = await _courseRepository.GetByInstitutionIdAsync(_institutionId);
                Courses.Clear();

                foreach (InstitutionCoursesListItemData iclid in courses)
                {
                    Courses.Add(iclid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching courses for institution with id {_institutionId}:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
