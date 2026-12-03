using System.Diagnostics.CodeAnalysis;
using trainer_companion.MVVM;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel : ObservableObjectBase
    {
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Address { get; set; }

        [SetsRequiredMembers]
        public InstitutionDetailsViewModel(string name, string email, string address)
        {
            Name = name;
            Email = email;
            Address = address;
        }
    }
}
