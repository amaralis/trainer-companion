using System.Collections.ObjectModel;
using System.Diagnostics;
using trainer_companion.dto;
using trainer_companion.Interfaces;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Institutions;

namespace trainer_companion.ViewModels.Institutions
{
    internal class AllInstitutionsViewModel : ObservableObjectBase, IAsyncInitializable
    {
        private InstitutionRepository _institutionRepository = new InstitutionRepository();
        private InstitutionListItemData? _selectedInstitution;
        private int? _selectedInstitutionId; // Referenced by WPF
        public ObservableCollection<InstitutionListItemData> Institutions { get; } = new();
        public Action<int>? NewInstitutionSelected { get; set; }

        public InstitutionListItemData SelectedInstitution
        {
            get { return _selectedInstitution!; }
            set
            {
                _selectedInstitution = value;
                if (value is InstitutionListItemData clid)
                {
                    NewInstitutionSelected?.Invoke(clid.Id);

                }
            }
        }

        public async Task InitializeAsync()
        {
            try
            {
                IsLoading = true;
                List<InstitutionListItemData> institutions = await _institutionRepository.GetListItemDataAsync();
                Institutions.Clear();

                foreach (InstitutionListItemData ilid in institutions)
                {
                    Institutions.Add(ilid);
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine($"Error occurred while fetching institutions:\n{ex}");
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
