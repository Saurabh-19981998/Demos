using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _60_PartialClasses
{
    public partial class Employee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }

        public void DisplayIdAndFirstName()
        {
            Console.WriteLine($"Employee ID: {Id}");
            Console.WriteLine($"First Name: {FirstName}");
        }
    }
}
