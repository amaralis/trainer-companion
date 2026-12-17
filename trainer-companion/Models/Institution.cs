using System.Collections.ObjectModel;

namespace trainer_companion.Models
{
    /// <summary>
    /// Represents an institution, such as a school or training center, that may have trainees and other related entities.
    /// </summary>
    internal class Institution
    {
        public int Id { get; set; } // Primary key for the Institution entity
        public required string Name { get; set; } // NoteContent of the institution
        public required string Email { get; set; } // Contact email for the institution
        public string? Address { get; set; } // Optional address of the institution
        public ObservableCollection<Course> Courses { get; private set; } = new ObservableCollection<Course>(); // Trainees the user is teaching at the institution
    }
}
