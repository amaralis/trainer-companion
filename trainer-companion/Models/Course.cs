using System.Collections.ObjectModel;

namespace trainer_companion.Models
{

    internal class Course
    {
        public enum Types
        {
            Online,
            
            InPerson,
            
            Hybrid
        }

        public int Id { get; set; } // Primary key for the Course entity
        public required int InstitutionId { get; set; } // Foreign key for the associated institution
        public required string Name { get; set; } // Name of the course
        public required Types Type { get; set; } // The type of the course
        public Institution? Institution { get; set; } = null; // The institution associated with the course - Do not populate this property when creating a new course, only set the InstitutionId. The Institution property will be automatically populated when retrieving the course from the database.
        public ObservableCollection<Trainee> Trainees { get; private set; } = new(); // Collection of trainees enrolled in the course
    }
}
