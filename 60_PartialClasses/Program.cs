namespace _60_PartialClasses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // The compiler sees this as a single Employee class.
            Employee emp = new Employee();
            emp.Id = 101;
            emp.FirstName = "John";
            emp.LastName = "Doe"; // Property from EmployeeDetails.cs

            emp.DisplayIdAndFirstName(); // Method from Employee.cs
            emp.DisplayFullName(); // Method from EmployeeDetails.cs
        }
    }
}
