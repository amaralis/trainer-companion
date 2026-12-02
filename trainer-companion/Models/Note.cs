namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a trainee's note.
    /// </summary>
    /// <remarks>Associates note content with a specific trainee.</remarks>
    internal class Note
    {
        public int Id { get; set; } // Primary key for the Note entity
        public required int TraineeId { get; set; } // Foreign key for the associated Trainee entity
        /// <summary>
        /// The trainee associated with the note
        /// <remarks>
        /// Do not populate this property when creating a new note, only set the TraineeId. The Trainee property will be automatically populated when retrieving the note from the database.
        /// </remarks>
        /// </summary>
        public Trainee? Trainee { get; set; }
        public required string NoteContent { get; set; } // The content of the note, with a maximum length of 2000 characters
    }
}
