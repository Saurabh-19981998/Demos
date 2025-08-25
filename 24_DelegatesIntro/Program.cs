namespace _24_DelegatesIntro
{
    internal class Program
    {
        // STEP 1: Declare a Delegate
        // This defines the "shape" or "signature" of methods that this delegate can hold.
        // It's like saying: "I need a method that takes a string and returns nothing (void)."
        public delegate void MessageProcessor(string message);

        public delegate int Comparison<T>(T left, T right);

        static void Main(string[] args)
        {
            Console.WriteLine("--- Delegate Introduction ---");

            // STEP 2: Create instances of the delegate and assign methods to them.

            // Option A: Assign a static method
            // We're creating a delegate instance and telling it to point to the `LogMessageToConsole` method.
            MessageProcessor consoleLogger = AlertUserWithBeep;
            Console.WriteLine("\nUsing consoleLogger (static method):");
            consoleLogger("Hello from a static method!"); // STEP 3: Invoke the delegate

            // Option B: Assign an instance method
            // First, create an object of the class that contains the instance method.
            MyPrinter printer = new MyPrinter();
            MessageProcessor fileLogger = AlertUserWithBeep;
            Console.WriteLine("\nUsing fileLogger (instance method):");
            fileLogger("Hello from an instance method!"); // STEP 3: Invoke the delegate

            // Option C: Reassign the delegate to a different method
            Console.WriteLine("\nReassigning consoleLogger to another method:");
            consoleLogger = AlertUserWithBeep; // Now consoleLogger points to AlertUserWithBeep
            consoleLogger("Alert! Something important happened!"); // Invokes AlertUserWithBeep

            // You can also assign an anonymous method (lambda expression) directly
            MessageProcessor lambdaLogger = (msg) => Console.WriteLine($"[LAMBDA] {msg}");
            Console.WriteLine("\nUsing lambdaLogger (anonymous method):");
            lambdaLogger("Hello from a lambda!");

            Console.ReadKey(); // Keep console open
        }

        // A static method that matches the MessageProcessor delegate's signature
        static void LogMessageToConsole(string msg)
        {
            Console.WriteLine($"[CONSOLE] {msg}");
        }

        // An instance method that matches the MessageProcessor delegate's signature
        // This method belongs to an object, not the class itself.
        public class MyPrinter
        {
            public void LogMessageToFile(string msg)
            {
                // In a real app, this would write to a file. For demo, we simulate.
                Console.WriteLine($"[FILE] Writing '{msg}' to a log file...");
            }

            public void AlertUserWithBeep(string alertMsg)
            {
                Console.Beep(); // Makes a beep sound
                Console.WriteLine($"[BEEP ALERT] {alertMsg}");
            }
        }

        // Another static method, demonstrating re-assignment
        static void AlertUserWithBeep(string alertMsg)
        {
            Console.Beep(); // Makes a beep sound
            Console.WriteLine($"[BEEP ALERT] {alertMsg}");
        }
    }
}
