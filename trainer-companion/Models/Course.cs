using System.Collections.ObjectModel;
using System.ComponentModel;
using trainer_companion.Resources.Strings;

namespace trainer_companion.Models
{
    /// <summary>
    /// Represents a _course offered by an institution.
    /// </summary>
    /// <remarks>Trainees are associated with institutions and contain collections of enrolled
    /// trainees.
    /// </remarks>
    internal class Course
    {
        public enum Types
        {
            [Description("Online")]
            Online,
            [Description("In-Person")]
            InPerson,
            [Description("Hybrid")]
            Hybrid
        }

        public int Id { get; set; } // Primary key for the Course entity
        public required int InstitutionId { get; set; } // Foreign key for the associated institution
        public required string Name { get; set; } // Name of the _course
        public required Types Type { get; set; } // The type of the _course
        public string TypeDisplayName => Type switch
        {
            Types.Online => Strings.CourseType_Online,
            Types.InPerson => Strings.CourseType_InPerson,
            Types.Hybrid => Strings.CourseType_Hybrid,
            _ => Type.ToString()
        };
        /// <summary>
        /// The institution associated with the _course
        /// <remarks>
        /// Do not populate this property when creating a new _course, only set the InstitutionId. The Institution property will be automatically populated when retrieving the _course from the database.
        /// </remarks>
        /// </summary>
        public Institution? Institution { get; set; } = null;
        public ObservableCollection<Trainee> Trainees { get; private set; } = new(); // Collection of trainees enrolled in the _course
    }
}
