using System.ComponentModel.DataAnnotations.Schema;

namespace _50_EFDemo_ContosoUniversity.Models
{
    public class Course
    {

        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CourseID { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }

        // Navigation property: A course can have multiple enrollments
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
