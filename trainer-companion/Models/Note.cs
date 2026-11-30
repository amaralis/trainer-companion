namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a trainee's note.
    /// </summary>
    /// <remarks>Associates note content with a specific trainee.</remarks>
    internal class Note
    {
        public int Id { get; set; } // Primary key for the Note entity
        public virtual required Trainee Trainee { get; set; } // Navigation property to the associated Trainee entity
        public required string NoteContent { get; set; } // The content of the note, with a maximum length of 2000 characters
    }
}
