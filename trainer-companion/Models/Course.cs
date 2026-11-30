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
        public ObservableCollection<Trainee> Trainees { get; private set; } = new(); // Collection of trainees enrolled in the course
    }
}
