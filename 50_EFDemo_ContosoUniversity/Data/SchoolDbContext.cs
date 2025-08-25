using _50_EFDemo_ContosoUniversity.Models;
using Microsoft.EntityFrameworkCore;

namespace _50_EFDemo_ContosoUniversity.Data
{
    public class SchoolDbContext : DbContext
    {

        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options)
        {
            
        }

        //tables
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Student> Students { get; set; }

        // Override OnModelCreating to customize model behavior
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Explicitly set table names to be singular
            modelBuilder.Entity<Course>().ToTable("Course");
            modelBuilder.Entity<Enrollment>().ToTable("Enrollment");
            modelBuilder.Entity<Student>().ToTable("Student");
        }
    }
}
