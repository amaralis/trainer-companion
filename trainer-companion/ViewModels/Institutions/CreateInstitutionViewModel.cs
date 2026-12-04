using System.Diagnostics;
using System.Windows.Input;
using trainer_companion.Commands;
using trainer_companion.Models;
using trainer_companion.MVVM;
using trainer_companion.Repositories.Institutions;

namespace trainer_companion.ViewModels.Institutions
{
    class CreateInstitutionViewModel : ObservableObjectBase
    {
        private readonly InstitutionRepository _institutionRepository = new(); // Repository for managing institution data.
        public string Name { get; set; } = String.Empty; // The name of the institution to be created.
        public string Email { get; set; } = String.Empty; // The email address of the institution to be created.
        public string? Address { get; set; } // The address of the institution to be created.
        public ICommand AddInstitutionCommand { get; } // Command to trigger the addition of a new institution.
        public ICommand CancelCommand { get; } // Command to trigger the cancellation of institution creation.
        public EventHandler<Institution>? InstitutionAdded;
        public EventHandler? InstitutionCreationCancelled;

        public CreateInstitutionViewModel()
        {
            AddInstitutionCommand = new BtnClickAsyncRelayCommand(AddInstitutionAsync);
            CancelCommand = new BtnClickNoArgsRelayCommand(CancelCreation);
        }

        private async Task AddInstitutionAsync()
        {
            Institution i = new() { Name = Name, Email = Email, Address = Address };

            try
            {
                await _institutionRepository.SaveInstitutionAsync(i);
                InstitutionAdded?.Invoke(this, i);
            }
            catch(Exception ex)
            {
                Trace.WriteLine($"Error saving institution: {ex.Message}");
            }
        }

        private void CancelCreation()
        {
            InstitutionCreationCancelled?.Invoke(this, EventArgs.Empty);
        }
    }
}
