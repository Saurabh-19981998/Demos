using System;
using System.IO; // Required for FileNotFoundException
using System.Diagnostics;
using System.Collections; // Good for general debugging information, though not strictly needed for StackTrace

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Application Started.");

        // Scenario 1: Direct Exception within Main
        Console.WriteLine("\n--- Scenario 1: Exception in Main ---");
        try
        {
            
            SimulateSimpleError();
        }
        catch (Exception ex)
        {
            LogExceptionToConsole(ex, "Caught in Main (Scenario 1)");
        }

        // Scenario 2: Exception from a deeper call stack
        Console.WriteLine("\n--- Scenario 2: Exception from a deeper call stack ---");
        try
        {
            MethodA();
        }
        catch (Exception ex)
        {
            LogExceptionToConsole(ex, "Caught in Main (Scenario 2)");
        }

        // Scenario 3: Custom Exception with Inner Exception
        Console.WriteLine("\n--- Scenario 3: Custom Exception with Inner Exception ---");
        try
        {
            CallMethodThatThrowsCustomException();
        }
        catch (Exception ex) // Catching the base Exception to show InnerException
        {
            LogExceptionToConsole(ex, "Caught in Main (Scenario 3 - Custom with Inner)");
        }

        Console.WriteLine("\nApplication Finished. Press any key to exit.");
        Console.ReadKey();
    }

    /// <summary>
    /// Simulates a simple error that will cause a DivideByZeroException.
    /// </summary>
    private static void SimulateSimpleError()
    {
        Console.WriteLine("  --> Inside SimulateSimpleError()");
        int numerator = 10;
        int denominator = 0;
        int result = numerator / denominator; // This will throw DivideByZeroException
        Console.WriteLine($"Result: {result}"); // This line will not be reached
    }

    /// <summary>
    /// Calls MethodB, which calls MethodC, which throws an exception.
    /// This demonstrates how the StackTrace builds up.
    /// </summary>
    private static void MethodA()
    {
        Console.WriteLine("  --> Inside MethodA()");
        MethodB();
    }

    private static void MethodB()
    {
        Console.WriteLine("  --> Inside MethodB()");
        MethodC();
    }

    private static void MethodC()
    {
        Console.WriteLine("  --> Inside MethodC()");
        string filePath = "nonexistent_file_xyz.txt";
        // This line will throw a FileNotFoundException
        File.ReadAllText(filePath);
        Console.WriteLine("This line will not be reached in MethodC.");
    }

    /// <summary>
    /// Custom exception for demonstration.
    /// </summary>
    public class MyApplicationSpecificException : Exception
    {
        public MyApplicationSpecificException() { }
        public MyApplicationSpecificException(string message) : base(message) { }
        public MyApplicationSpecificException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Calls a method that wraps a FileNotFoundException in a custom exception.
    /// </summary>
    private static void CallMethodThatThrowsCustomException()
    {
        Console.WriteLine("  --> Inside CallMethodThatThrowsCustomException()");
        try
        {
            MethodC(); // This will throw FileNotFoundException
        }
        catch (FileNotFoundException ex)
        {
            // Wrap the original exception in our custom exception
            throw new MyApplicationSpecificException(
                "A file operation failed during an important application process.", ex);
        }
    }


    /// <summary>
    /// Logs the details of an exception to the console.
    /// This method is where we extract and display the crucial information.
    /// </summary>
    /// <param name="ex">The exception object to log.</param>
    /// <param name="context">A descriptive string for where the exception was caught.</param>
    private static void LogExceptionToConsole(Exception ex, string context)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n*** EXCEPTION CAUGHT *** ({context})");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Type: {ex.GetType().FullName}");
        Console.WriteLine($"Message: {ex.Message}");
        Console.ForegroundColor = ConsoleColor.Cyan;

        // The StackTrace is the key here!
        Console.WriteLine($"Source: {ex.Source}"); // Assembly or application name where the error originated
        Console.WriteLine($"TargetSite: {ex.TargetSite?.Name}"); // The name of the method that threw the exception

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n--- STACK TRACE ---");
        Console.ResetColor(); // Reset color before printing stack trace as it can be long
        Console.WriteLine(ex.StackTrace);

        // Check for inner exceptions (chained exceptions)
        if (ex.InnerException != null)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n--- INNER EXCEPTION ---");
            Console.ResetColor();
            LogExceptionToConsole(ex.InnerException, "Inner Exception"); // Recursively log inner exception
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("***********************\n");
        Console.ResetColor();
    }
}