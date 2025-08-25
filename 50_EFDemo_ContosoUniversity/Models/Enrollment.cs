namespace _50_EFDemo_ContosoUniversity.Models
{
    public enum Grade // Enum for possible grades
    {
        A, B, C, D, F
    }

    public class Enrollment
    {
        public int EnrollmentID { get; set; } // Primary Key
        public int CourseID { get; set; } // Foreign Key to Course
        public int StudentID { get; set; } // Foreign Key to Student
        public Grade? Grade { get; set; } // Nullable enum for grade

        // Navigation properties for one-to-one relationship (from Enrollment's perspective)
        public Course Course { get; set; }
        public Student Student { get; set; }
    }
}
