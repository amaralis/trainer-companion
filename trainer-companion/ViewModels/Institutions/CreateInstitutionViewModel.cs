using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Institutions
{
    class CreateInstitutionViewModel : ObservableObjectBase
    {
        public string? Name { get; set; } // The name of the institution to be created.
        public string? Email { get; set; } // The email address of the institution to be created.
        public string? Address { get; set; } // The address of the institution to be created.
    }
}
