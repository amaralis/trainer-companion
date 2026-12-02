using System.Collections.ObjectModel;

namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a trainee who is enrolled in courses and may have associated notes.
    /// </summary>
    internal class Trainee
    {
        public int Id { get; set; } // Primary key for the Trainee entity
        public required string Name { get; set; } // NoteContent of the trainee
        public required string Email { get; set; } // Email address of the trainee
        public ObservableCollection<Course> Courses { get; private set; } = new(); // Collection of courses the trainee is enrolled in
        public ObservableCollection<Note> Notes { get; private set; } = new(); // Collection of notes associated with the trainee
    }
}
