namespace _26_DelegateTypes
{
    internal class Program
    {
        static void PrintMessage(string msg) => Console.WriteLine($"Print: {msg}");
        static void LogInfo(string info) => Console.WriteLine($"Log: {info}");
        static void ProcessData(int value1, double value2) => Console.WriteLine($"Processing: {value1} and {value2}");
        static void DoNothing() => Console.WriteLine("Doing nothing...");

        static void DoSomething()
        {
            Console.WriteLine("Doing nothing...");
            return;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("--- Strongly Typed Delegates: Action ---");

            // Action: Takes no parameters, returns void
            Action noArgsAction = DoSomething;
            noArgsAction(); // Invoke
            // Example of assigning a lambda:
            Action lambdaNoArgs = () => Console.WriteLine("Lambda: Doing nothing specific!");
            lambdaNoArgs();

            // Action<T>: Takes one parameter of type T, returns void
            Action<string> stringAction = PrintMessage;
            stringAction("Hello from Action<string>!");
            // Example with a lambda:
            Action<string> logAction = (message) => Console.WriteLine($"Lambda Log: {message}");
            logAction("This is a lambda-driven log message.");

            // Action<T1, T2>: Takes two parameters of type T1 and T2, returns void
            Action<int, double> multiArgsAction = ProcessData;
            multiArgsAction(42, 3.14);
            // Example with a lambda:
            Action<string, int> userAction = (name, age) => Console.WriteLine($"User {name} is {age} years old.");
            userAction("Alice", 30);

            Console.WriteLine("\nAction delegates used for void-returning methods with various parameter counts.");
        }
        // ... (remaining Main content to follow) ...
    }
}
