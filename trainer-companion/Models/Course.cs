using System.Collections.ObjectModel;
using System.ComponentModel;
using trainer_companion.Resources.Strings;

namespace trainer_companion.Models
{

    internal class Course
    {
        // Types of the course, e.g., online or in-person
        public enum Types
        {
            Online,
            
            InPerson,
            
            Hybrid
        }

        public int Id { get; set; } // Primary key for the Course entity
        public required string Name { get; set; } // Name of the course
        public Course.Types Type { get; set; } // The type of the course
        public ObservableCollection<Trainee> Trainees { get; private set; } = new(); // Collection of trainees enrolled in the course
    }
}
