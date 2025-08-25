using System.Diagnostics;

namespace Performance_Dignostic_Tools
{
    internal class Program
    {
              static void Main(string[] args)
            {
                Console.WriteLine("Application started. Press any key to begin a long calculation.");
                Console.ReadKey();

                // The method we suspect is causing the slowdown.
                SimulateHeavyComputation();

                Console.WriteLine("Calculation complete. Press any key to exit.");
                Console.ReadKey();
        }
        static void SimulateHeavyComputation()
        {
            Console.WriteLine("Performing heavy computation...");
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            long result = 0;
            for (int i = 0; i < 50000; i++)
            {
                // A nested loop to intentionally slow down the process
                for (int j = 0; j < 50000; j++)
                {
                    result += i + j;
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"Computation finished in {stopwatch.ElapsedMilliseconds} ms. Result: {result}");
        }
    }
}
