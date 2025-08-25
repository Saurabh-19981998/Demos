using System.Reflection;

namespace _33_ReflectionDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Reflection Basics ---");

            // GetType() on a variable
            int i = 42;
            Type typeOfInt = i.GetType(); // 'Type' is the central class for reflection
            Console.WriteLine($"Type of 'i': {typeOfInt}"); // Output: System.Int32

            string s = "Hello C#";
            Type typeOfString = s.GetType();
            Console.WriteLine($"Type of 's': {typeOfString}"); // Output: System.String

            // GetType() on a known type
            Type typeFromKnownClass = typeof(Program); // Using 'typeof' operator
            Console.WriteLine($"Type of 'Program' class: {typeFromKnownClass}"); // Output: AttributesDemo.Program

            // Getting Assembly Information
            // The 'Assembly' class represents a loaded assembly (.dll or .exe).
            Assembly coreAssembly = typeof(int).Assembly; // Get the assembly where int (System.Int32) is defined
            Console.WriteLine($"\nAssembly where int is defined: {coreAssembly.FullName}");
            // Output: System.Private.CoreLib, Version=x.x.x.x, Culture=neutral, PublicKeyToken=...

            Assembly currentAssembly = Assembly.GetExecutingAssembly(); // Get the assembly of the current running code
            Console.WriteLine($"Current executing assembly: {currentAssembly.FullName}");
            Console.WriteLine("-------------------------\n");
        }
    }
}
