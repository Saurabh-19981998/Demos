namespace _52_TaskDemo
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("--- Task Parallel Library (TPL) Demo ---");
            Console.WriteLine($"Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");

            // --- Scenario 1: Task.Run (Easier than raw Thread) ---
            Console.WriteLine("\n--- Task.Run Demo (similar to background thread) ---");

            // Task.Run automatically uses the Thread Pool.
            // It returns a Task object, which can represent the operation's completion.
            Task backgroundTask = Task.Run(() => DoLongRunningTask()); // Pass a lambda or method group

            Console.WriteLine("Main Thread continuing its work while Task runs...");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Main Thread doing its work... ({i + 1}/5)");
                Thread.Sleep(200);
            }

            Console.WriteLine("Main Thread finished its immediate work.");
            Console.WriteLine("Waiting for Task to complete...");
            backgroundTask.Wait(); // 'Wait()' is like 'Join()', blocking until the task finishes.
                                   // In real async code, you'd use 'await' instead.

            Console.WriteLine("Task completed.");

            // --- Scenario 2: Parallel.For (Parallel Processing) ---
            Console.WriteLine("\n--- Parallel.For Demo (Leveraging multiple cores) ---");
            List<int> numbers = Enumerable.Range(1, 10).ToList(); // Create numbers 1 to 10

            Console.WriteLine("Starting Parallel.For to process numbers...");
            // Parallel.For automatically manages threads from the Thread Pool
            // to process iterations concurrently.
            Parallel.For(0, numbers.Count, i =>
            {
                Console.WriteLine($"  Processing number {numbers[i]} on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
                Thread.Sleep(100); // Simulate some CPU-bound work
            });
            Console.WriteLine("Parallel.For finished processing numbers.");

            // --- Scenario 3: Task<TResult> (Getting a result) ---
            Console.WriteLine("\n--- Task<TResult> Demo (Getting a result from a background operation) ---");

            // Task.Run can return a Task<TResult> for methods that return a value.
            Task<int> sumTask = Task.Run(() => CalculateSum(1, 10));

            Console.WriteLine("Main Thread doing other things while sum calculation runs...");
            // Do some other work...
            Thread.Sleep(500);

            Console.WriteLine("Retrieving sum from the Task...");
            int sum = sumTask.Result; // .Result blocks until the task completes and returns its value.
                                      // Again, in async code, you'd use 'await sumTask'.
            Console.WriteLine($"Calculated Sum: {sum}");

            Console.WriteLine("\nAll TPL demos finished. Press any key to exit.");
            Console.ReadKey();
        }

        // Re-using the long-running task from before
        private static void DoLongRunningTask()
        {
            Console.WriteLine($"  Background Task Thread ID: {Thread.CurrentThread.ManagedThreadId} starting long task.");
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"  Background Task processing... ({i + 1}/10)");
                Thread.Sleep(200); // Simulate a delay
            }
            Console.WriteLine("  Background Task finished its long task.");
        }

        // Method to be run by Task<TResult>
        private static int CalculateSum(int start, int end)
        {
            Console.WriteLine($"  Calculating sum from {start} to {end} on Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            int total = 0;
            for (int i = start; i <= end; i++)
            {
                total += i;
                Thread.Sleep(50); // Simulate some work per iteration
            }
            Console.WriteLine($"  Sum calculation finished.");
            return total;
        }
    }
}
