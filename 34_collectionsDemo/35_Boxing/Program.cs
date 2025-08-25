namespace _35_Boxing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Boxing Example ---");

            int myInt = 100; // myInt is a value type, stored on the stack

            // Boxing: Implicitly converting int (value type) to object (reference type)
            object myObject = myInt; // A new object is created on the heap, and 100 is copied into it.
                                     // myObject now holds a reference to that new object.

            Console.WriteLine($"Original int: {myInt}");
            Console.WriteLine($"Boxed object: {myObject}");

            // Let's modify the original int to show they are separate memory locations
            myInt = 200;

            Console.WriteLine($"\nModified original int: {myInt}");
            Console.WriteLine($"Boxed object (still holds original value): {myObject}"); // myObject still holds 100

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
