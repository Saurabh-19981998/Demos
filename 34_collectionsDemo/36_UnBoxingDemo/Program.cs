namespace _36_UnBoxingDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Unboxing Example ---");

            int originalInt = 123;
            object boxedObject = originalInt; // Boxing

            // Unboxing: Explicitly converting object (reference type) back to int (value type)
            int unboxedInt = (int)boxedObject; // The (int) is the explicit cast required for unboxing

            Console.WriteLine($"Boxed object value: {boxedObject}");
            Console.WriteLine($"Unboxed int value: {unboxedInt}");

            // What happens if you try to unbox to an incompatible type?
            try
            {
                object anotherBoxedObject = 456;
                // Trying to unbox an int from an object into a double
                double invalidUnbox = (double)anotherBoxedObject; // This will throw InvalidCastException
                Console.WriteLine($"This line will not be reached: {invalidUnbox}");
            }
            catch (InvalidCastException ex)
            {
                Console.WriteLine($"\nERROR: Cannot unbox to an incompatible type! {ex.Message}");
            }

            // What happens if you unbox a null?
            try
            {
                object nullObject = null;
                int unboxedNull = (int)nullObject; // This will throw NullReferenceException
                Console.WriteLine($"This line will not be reached: {unboxedNull}");
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine($"\nERROR: Cannot unbox a null object! {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
