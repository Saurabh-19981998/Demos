using System.Diagnostics.Tracing;
using System.Text.RegularExpressions;

namespace DelegatesBasics
{
    internal class Program
    {
        // ... inside Program class ...

        // Declare a delegate type for actions that take a message and return nothing
        public delegate void MessageHandler(string message);

        static void Main(string[] args)
        {

            Console.WriteLine("\n--- Multicast Delegate Demo ---");

            // Create a multicast delegate instance
            MessageHandler multicastDelegate = null;

            // Add methods to the delegate using +=
            multicastDelegate += LogToConsole;
            multicastDelegate += SendEmailNotification; // Imagine this sends an email!
            multicastDelegate += SaveToDatabase;        // Imagine this saves to a DB!

            Console.WriteLine("Invoking multicast delegate...");
            if (multicastDelegate != null) // Always check for null before invoking a delegate
            {
                multicastDelegate("Important system update!");
            }

            Console.WriteLine("\nRemoving a method from multicast delegate...");
            multicastDelegate -= SendEmailNotification; // Remove one method
            if (multicastDelegate != null)
            {
                multicastDelegate("Minor system alert.");
            }
            else
            {
                Console.WriteLine("Delegate is now null after removal.");
            }
        }

        static void LogToConsole(string msg)
        {
            Console.WriteLine($"[Console Log]: {msg}");
        }

        static void SendEmailNotification(string msg)
        {
            Console.WriteLine($"[Email Sender]: Sending email: '{msg}' to admin@example.com");
        }

        static void SaveToDatabase(string msg)
        {
            Console.WriteLine($"[Database Saver]: Saving log entry: '{msg}' to system_logs table.");
        }

    }
 }

