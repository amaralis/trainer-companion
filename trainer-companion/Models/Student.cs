using System.Collections.ObjectModel;

namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a student and their associated notes.
    /// </summary>
    internal class Student
    {
        public int Id { get; set; } // Primary key for the Student entity
        public required string Name { get; set; }
        public ObservableCollection<Note> Notes { get; private set; } = new ObservableCollection<Note>();
    }
}
