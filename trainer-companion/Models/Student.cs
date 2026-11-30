using System.Collections.ObjectModel;

namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a student who is enrolled in courses and may have associated notes.
    /// </summary>
    internal class Student
    {
        public int Id { get; set; } // Primary key for the Student entity
        public required string Name { get; set; } // Name of the student
        public ObservableCollection<Course> Courses { get; private set; } = new(); // Collection of courses the student is enrolled in
        public ObservableCollection<Note> Notes { get; private set; } = new(); // Collection of notes associated with the student
    }
}
