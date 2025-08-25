using System.Runtime.InteropServices;

namespace _51_ThreadDemo
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Multithreading Demo ---");
            Console.WriteLine($"Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            // Create a new Thread instance
            Thread backgroundThread = new Thread(DoLongRunningTask);

            // Start the thread. This will cause DoLongRunningTask to execute
            // on a new, separate thread concurrently with the Main thread.
            Console.WriteLine("Starting background thread...");
            backgroundThread.Start();

            // The Main thread continues its work immediately
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Main Thread doing its work... ({i + 1}/5)");
                Thread.Sleep(200); // Simulate some work
            }

            Console.WriteLine("Main Thread finished its immediate work.");

            // Wait for the background thread to complete
            // This is a blocking call. The Main thread will pause here until backgroundThread finishes.
            Console.WriteLine("Waiting for background thread to complete...");
            backgroundThread.Join(); // 'Join' means: "wait for this thread to finish"

            Console.WriteLine("Background thread completed.");
            Console.WriteLine("All threads finished. Press any key to exit.");
            Console.ReadKey();
        }

        // This method will be executed by our new thread
        private static void DoLongRunningTask()
        {
            Console.WriteLine($"  Background Thread ID: {Thread.CurrentThread.ManagedThreadId} starting long task.");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"  Background Thread processing... ({i + 1}/10)");
                Thread.Sleep(500); // Simulate a delay (e.g., file I/O, complex calculation)
            }
            Console.WriteLine("  Background Thread finished its long task.");
        }
    }
}
