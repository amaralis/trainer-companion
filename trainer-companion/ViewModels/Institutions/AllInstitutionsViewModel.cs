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
        private Institution? _selectedInstitution;

        public Institution SelectedInstitution
        {
            get { return _selectedInstitution!; }
            set
            {
                _selectedInstitution = value;
                SelectedInstitutionChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public EventHandler? SelectedInstitutionChanged;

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

    }
}
