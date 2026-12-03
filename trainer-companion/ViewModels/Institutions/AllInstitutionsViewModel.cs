using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.Interfaces;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Institutions;

namespace trainer_companion.ViewModels.Institutions
{
    internal class AllInstitutionsViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private InstitutionRepository _institutionRepository = new InstitutionRepository();
        public ObservableCollection<Institution> Institutions { get; } = new();
        public EventHandler<Institution>? SelectedInstitutionChanged;
        private Institution? _selectedInstitution;

        public Institution SelectedInstitution
        {
            get { return _selectedInstitution!; }
            set
            {
                _selectedInstitution = value;
                SelectedInstitutionChanged?.Invoke(this, value);
                OnPropertyChanged();
            }
        }

        public async Task InitializeAsync()
        {
            Institutions.Clear();
            IsLoading = true;

            try
            {
                var institutions = await _institutionRepository.GetAllInstitutionsAsync();

                foreach (Institution i in institutions)
                {
                    Institutions.Add(i);
                }

                if (Institutions.Count > 0)
                {
                    SelectedInstitution = Institutions[0];
                }

            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching institutions: {ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        public void SelectInstitutionById(int id)
        {
            var institution = Institutions.Single(i => i.Id == id);
            SelectedInstitution = institution;
        }
    }
}
