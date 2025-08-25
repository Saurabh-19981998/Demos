namespace _23_iteratorDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Generating Even Numbers ---");
            foreach (int evenNum in GetEvenNumbers(10)) // Consume the iterator
            {
                Console.WriteLine($"Received: {evenNum}");
            }
            Console.WriteLine("--- Finished Even Numbers ---");
        }

        // Iterator Method: Returns IEnumerable<int>
        static IEnumerable<int> GetEvenNumbers(int max)
        {
            Console.WriteLine("  (Iterator: Starting to generate...)");
            for (int i = 0; i <= max; i += 2)
            {
                Console.WriteLine($"  (Iterator: Yielding {i})");
                yield return i; // Return this value and pause
            }
            Console.WriteLine("  (Iterator: Done generating.)");
        }
    }
}
