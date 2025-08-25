using _23_PassByValuePassByReference;
using static _23_PassByValuePassByReference.ParameterPassingExamples;

namespace _23_PassByValuePassByReference
{
    public class ParameterPassingExamples
    {
        // --- Value Type (int) ---
        public void ModifyValueTypeByValue(int number)
        {
            Console.WriteLine($"\tInside ModifyValueTypeByValue - Before: {number}");
            number = 100; // This changes the COPY, not the original
            Console.WriteLine($"\tInside ModifyValueTypeByValue - After: {number}");
        }

        public void ModifyValueTypeByRef(ref int number)
        {
            Console.WriteLine($"\tInside ModifyValueTypeByRef - Before: {number}");
            number = 200; // This changes the ORIGINAL variable
            Console.WriteLine($"\tInside ModifyValueTypeByRef - After: {number}");
        }

        // --- Using 'out' keyword ---
        public void GetMultipleValues(int input, out int squared, out int cubed)
        {
            squared = input * input;
            cubed = input * input * input;
            Console.WriteLine($"\tInside GetMultipleValues: Squared={squared}, Cubed={cubed}");
        }

        // --- Using 'in' keyword ---
        public void ProcessLargeStruct(in MyLargeStruct data)
        {
            // data.X = 50; // This would cause a compile-time error: Cannot assign to variable 'data' because it is a 'in' parameter
            Console.WriteLine($"\tInside ProcessLargeStruct (read-only): X={data.X}, Y={data.Y}");
            // You can still access members, just not modify them directly.
        }

        public struct MyLargeStruct // Define a struct for 'in' example
        {
            public int X;
            public int Y;
            public MyLargeStruct(int x, int y) { X = x; Y = y; }
        }
    }
 }

    internal class Program
    {
        static void Main(string[] args)
        {
            var paramExamples = new ParameterPassingExamples();

            Console.WriteLine("\n--- Passing Value Type (int) ---");
            int myInt = 10;
            Console.WriteLine($"Main - Before calling by value: {myInt}");
            paramExamples.ModifyValueTypeByValue(myInt); // Pass by value
            Console.WriteLine($"Main - After calling by value: {myInt}"); // myInt is still 10


            Console.WriteLine("\n--- Passing Value Type (int) by REF ---");
            int myIntRef = 20;
            Console.WriteLine($"Main - Before calling by ref: {myIntRef}");
            paramExamples.ModifyValueTypeByRef(ref myIntRef); // Pass by reference
            Console.WriteLine($"Main - After calling by ref: {myIntRef}"); // myIntRef is now 200

            Console.WriteLine("\n--- Using OUT Keyword ---");
            int inputNum = 5;
            int outputSquared; // No need to initialize
            int outputCubed;   // No need to initialize
            paramExamples.GetMultipleValues(inputNum, out outputSquared, out outputCubed);
            Console.WriteLine($"Main - Squared: {outputSquared}, Cubed: {outputCubed}");


            Console.WriteLine("\n--- Using IN Keyword ---");
            MyLargeStruct myStruct = new MyLargeStruct(10, 20);
            Console.WriteLine($"Main - Before calling with in: X={myStruct.X}, Y={myStruct.Y}");
            paramExamples.ProcessLargeStruct(in myStruct);
            Console.WriteLine($"Main - After calling with in: X={myStruct.X}, Y={myStruct.Y}"); // Unchanged
    }
}
