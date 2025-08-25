namespace _50_EFDemo_ContosoUniversity.Models
{
    public class Student
    {
        public int ID { get; set; } // Primary Key (PK) by convention
        public string LastName { get; set; }
        public string FirstMidName { get; set; }
        public DateTime EnrollmentDate { get; set; }

        // Navigation property: A student can have multiple enrollments
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
