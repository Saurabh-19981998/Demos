namespace _45_IEnumAndIQuer
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>
                    {
                        new Student { Id = 1, Name = "Alice", Age = 20, GPA = 3.8 },
                        new Student { Id = 2, Name = "Bob", Age = 22, GPA = 3.5 },
                        new Student { Id = 3, Name = "Charlie", Age = 21, GPA = 3.9 },
                        new Student { Id = 4, Name = "David", Age = 20, GPA = 3.2 },
                        new Student { Id = 5, Name = "Eve", Age = 23, GPA = 3.7 }
                    };
            IEnumerable<Student> youngStudentsEnumerable = students.Where(s => s.Age <= 21);

            foreach (var student in youngStudentsEnumerable) // Query executes here
            {
                Console.WriteLine($"- {student.Name}, Age: {student.Age}, GPA: {student.GPA}");
            }

            IQueryable<Student> youngStudentsQueryableInMemory = students.AsQueryable().Where(s => s.Age <= 21);


            foreach (var student in youngStudentsQueryableInMemory) // Query executes here
            {
                Console.WriteLine($"- {student.Name}, Age: {student.Age}, GPA: {student.GPA}");
            }
        }
    }
}
