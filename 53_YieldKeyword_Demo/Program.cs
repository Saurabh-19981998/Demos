namespace _53_YieldKeyword_Demo
{
     internal class Program
    {
        // Lame Example: Simple counting
        public static IEnumerable<int> CountTo(int max)
        {
            Console.WriteLine("Lame Example: CountTo method started.");
            for (int i = 1; i <= max; i++)
            {
                Console.WriteLine($"Lame Example: Yielding {i}");
                yield return i;
            }
            Console.WriteLine("Lame Example: CountTo method finished.");
        }

        // Technical Example: Filtering large data without creating intermediate lists
        public static IEnumerable<int> GetEvenNumbers(IEnumerable<int> numbers)
        {
            Console.WriteLine("Technical Example: GetEvenNumbers method started.");
            foreach (var num in numbers)
            {
                if (num % 2 == 0)
                {
                    Console.WriteLine($"Technical Example: Yielding even number {num}");
                    yield return num;
                }
            }
            Console.WriteLine("Technical Example: GetEvenNumbers method finished.");
        }

        // Real-time Example: Reading large log file line by line
        // First, create a dummy log file for this example:
        // Create a file named 'large_log.txt' in your project's output directory (e.g., bin/Debug/net8.0/)
        // or specify a full path.
        // You can paste many lines like this into large_log.txt:
        // [2025-07-24 10:00:01] INFO: User logged in: JohnDoe
        // [2025-07-24 10:00:05] WARN: Disk space low.
        // [2025-07-24 10:00:10] INFO: Data processed.
        // [2025-07-24 10:00:15] ERROR: Database connection failed!
        // [2025-07-24 10:00:20] INFO: Application started.
        public static IEnumerable<string> ReadLogFileLines(string filePath)
        {
            Console.WriteLine($"Real-time Example: Starting to read log file: {filePath}");
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: Log file not found at {filePath}");
                yield break; // Exit gracefully
            }

            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    // Potentially add a filter here, e.g., only yield lines with "ERROR"
                    // if (line.Contains("ERROR"))
                    // {
                    //    Console.WriteLine($"Real-time Example: Yielding error line.");
                    //    yield return line;
                    // }
                    Console.WriteLine($"Real-time Example: Yielding line.");
                    yield return line;
                }
            }
            Console.WriteLine("Real-time Example: Finished reading log file.");
        }


        // Example of a potentially infinite sequence (Fibonacci)
        public static IEnumerable<long> GetFibonacciSequence()
        {
            long a = 0;
            long b = 1;

            yield return a; // First Fibonacci number
            yield return b; // Second Fibonacci number

            while (true) // Potentially infinite, but consumer controls how many are taken
            {
                long next = a + b;
                yield return next;
                a = b;
                b = next;
            }
        }


        static void Main(string[] args)
        {
            Console.WriteLine("--- Lame Example: Basic Counting ---");
            foreach (var number in CountTo(3))
            {
                Console.WriteLine($"Main: Received {number}");
            }
            Console.WriteLine("Lame Example completed.\n");


            Console.WriteLine("--- Technical Example: Filtering Even Numbers ---");
            List<int> largeListOfNumbers = Enumerable.Range(1, 10).ToList(); // Imagine 1,000,000 numbers
            Console.WriteLine("Technical Example: Calling GetEvenNumbers...");
            foreach (var evenNum in GetEvenNumbers(largeListOfNumbers))
            {
                Console.WriteLine($"Main: Found even number: {evenNum}");
                if (evenNum >= 6) // Stop early to demonstrate deferred execution
                {
                    Console.WriteLine("Main: Stopping early after 6.");
                    break;
                }
            }
            Console.WriteLine("Technical Example completed.\n");

            Console.WriteLine("--- Real-time Example: Processing Large Log File ---");
            string logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "large_log.txt");

            // Create a dummy log file if it doesn't exist
            if (!File.Exists(logFilePath))
            {
                Console.WriteLine($"Creating dummy log file at: {logFilePath}");
                using (StreamWriter sw = new StreamWriter(logFilePath))
                {
                    for (int i = 1; i <= 20; i++)
                    {
                        string level = "INFO";
                        if (i % 5 == 0) level = "WARN";
                        if (i % 7 == 0) level = "ERROR";
                        sw.WriteLine($"[2025-07-24 10:{i:D2}:00] {level}: Log entry {i}.");
                    }
                }
                Console.WriteLine("Dummy log file created.");
            }

            // Process only the first few error lines
            Console.WriteLine("Real-time Example: Processing only error lines...");
            var errorLines = ReadLogFileLines(logFilePath)
                                .Where(line => line.Contains("ERROR")) // LINQ operations also work with yield
                                .Take(2); // Take only the first 2 error lines

            foreach (var line in errorLines)
            {
                Console.WriteLine($"Main: Processed Error Log: {line}");
            }
            Console.WriteLine("Real-time Example completed.\n");


            Console.WriteLine("--- Fibonacci Sequence Example ---");
            Console.WriteLine("Generating first 10 Fibonacci numbers:");
            int count = 0;
            foreach (var fibNum in GetFibonacciSequence())
            {
                Console.Write($"{fibNum} ");
                count++;
                if (count >= 10)
                {
                    break; // Stop after 10 numbers
                }
            }
            Console.WriteLine("\nFibonacci Example completed.\n");


            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
