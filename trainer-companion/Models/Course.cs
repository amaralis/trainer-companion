using System.Collections.ObjectModel;

namespace trainer_companion.Models
{
    public enum Type
    {
        Online,
        InPerson,
        Mixed
    }

    internal class Course
    {
        public int Id { get; set; } // Primary key for the Course entity
        public required string Name { get; set; } // Name of the course
        public required Type Type { get; set; } // Type of the course, e.g., online or in-person
        public ObservableCollection<Student> Students { get; private set; } = new(); // Collection of students enrolled in the course
        public ObservableCollection<Institution> Institutions { get; private set; } = new(); // Collection of institutions the course is taught at
    }
}
