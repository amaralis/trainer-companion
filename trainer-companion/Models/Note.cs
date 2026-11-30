namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a student's note.
    /// </summary>
    /// <remarks>Associates note content with a specific student.</remarks>
    internal class Note
    {
        public int Id { get; set; } // Primary key for the Note entity
        public virtual required Student Student { get; set; } // Navigation property to the associated Student entity
        public required string NoteContent { get; set; } // The content of the note, with a maximum length of 2000 characters
    }
}
