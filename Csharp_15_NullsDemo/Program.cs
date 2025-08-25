using System.Diagnostics.CodeAnalysis;

namespace Csharp_15_NullsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This means: 'middleName' MAY or MAY NOT have a value. It CAN be null.
            string? middleName1 = "Grace"; // Has a value
            string? middleName2 = null;    // Legally null
            string? middleName3 = null;

            //Console.WriteLine(middleName3.Length);
            //Console.WriteLine(middleName2.Length);

            Console.WriteLine($"Middle Name 1: {middleName1}"); // Grace
            Console.WriteLine($"Middle Name 2: {middleName2}"); // (Prints nothing or "null" depending on Console.WriteLine's overload, but doesn't crash)

            // If you try to use middleName2 without checking, the COMPILER will give you a WARNING:
            // Console.WriteLine(middleName2.Length); // Warning! "Dereference of a possibly null reference."

            // To safely use a nullable string, you must check for null first:
            if (middleName2 != null)
            {
                Console.WriteLine($"Middle Name 2 Length: {middleName2.Length}"); // This code is safe
            }
            else
            {
                Console.WriteLine("Middle Name 2 is not provided.");
            }

            // Or use the null-conditional operator '?.'
            Console.WriteLine($"Middle Name 1 Length (safe): {middleName1?.Length}"); // Prints 5
            Console.WriteLine($"Middle Name 2 Length (safe): {middleName2?.Length}"); // Prints nothing (or empty line)

            // Or use the null-coalescing operator '??' to provide a default
            Console.WriteLine($"Middle Name 2 Display: {middleName2 ?? "N/A"}"); // Prints N/A


            void PrintMessageUpper(string? message)
            {
                if (!IsNull(message)) // Compiler needs a hint about IsNull
                {
                    Console.WriteLine($"{DateTime.Now}: {message.ToUpper()}"); // Before attribute, this might warn
                }
            }

            bool IsNull([NotNullWhen(false)] string? s) => s == null; // Tells compiler: "If I return false, 's' is not null"

            // Usage:
            PrintMessageUpper("Hello");   // Works
            PrintMessageUpper(null);      // No NRE if IsNull works, but no output.
        }
    }
}
