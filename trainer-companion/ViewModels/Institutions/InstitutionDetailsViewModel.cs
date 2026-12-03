using System.Diagnostics.CodeAnalysis;

namespace trainer_companion.ViewModels.Institutions
{
    internal class InstitutionDetailsViewModel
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
