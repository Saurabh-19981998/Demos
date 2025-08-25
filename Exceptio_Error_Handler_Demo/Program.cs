using System;
using System.IO; // For file operations
using System.Net.Http; // For HTTP client examples

public class Program
{
    // --- Example 1: Basic Division by Zero (as in document) ---
    static double SafeDivision(double x, double y)
    {
        Console.WriteLine($"Attempting safe division of {x} by {y}");
        if (y == 0)
        {
            Console.WriteLine("  Error: Detected division by zero in SafeDivision.");
            throw new DivideByZeroException("Cannot divide by zero."); // Custom message
        }
        return x / y;
    }

    // --- Example 2: Exception Propagation (Call Stack) ---
    static void MethodC()
    {
        Console.WriteLine("  MethodC: About to throw an exception.");
        throw new InvalidOperationException("Something went wrong in MethodC!");
    }

    static void MethodB()
    {
        Console.WriteLine(" MethodB: Calling MethodC...");
        MethodC(); // Calls MethodC, which throws
        Console.WriteLine(" MethodB: This line will not be reached.");
    }

    static void MethodA()
    {
        Console.WriteLine("MethodA: Calling MethodB...");
        try
        {
            MethodB(); // Calls MethodB, which calls MethodC, which throws
            Console.WriteLine("MethodA: This line will not be reached.");
        }
        catch (InvalidOperationException ex) // Catches the specific exception
        {
            Console.WriteLine($"MethodA: Caught an exception: {ex.Message}");
            // We've handled it here, it won't propagate further unless rethrown
        }
        Console.WriteLine("MethodA: Finished.");
    }

    // --- Example 3: Using finally for Resource Cleanup ---
    static void ProcessFile(string filePath, bool causeError)
    {
        FileStream fs = null; // Declare outside try for finally access
        Console.WriteLine($"\nAttempting to process file: {filePath}. Cause error: {causeError}");
        try
        {
            fs = new FileStream(filePath, FileMode.OpenOrCreate);
            Console.WriteLine("  File stream opened.");

            if (causeError)
            {
                Console.WriteLine("  Intentionally causing an error (e.g., simulating disk full).");
                throw new IOException("Simulated disk full error.");
            }

            // Simulate some file writing
            byte[] data = System.Text.Encoding.UTF8.GetBytes("Hello, Exception Handling!");
            fs.Write(data, 0, data.Length);
            Console.WriteLine("  Data written to file.");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"  Catch Block: File not found error: {ex.Message}");
        }
        catch (IOException ex) // Catch the simulated I/O error
        {
            Console.WriteLine($"  Catch Block: I/O error: {ex.Message}");
        }
        catch (Exception ex) // General catch-all (less specific, handled last)
        {
            Console.WriteLine($"  Catch Block: General error: {ex.Message}");
            // If we caught System.Exception and couldn't fully handle, we might rethrow:
            // throw; // Preserves original stack trace
        }
        finally
        {
            // This block ALWAYS executes
            if (fs != null)
            {
                fs.Close(); // Close the file stream
                Console.WriteLine("  Finally Block: File stream successfully closed.");
            }
            else
            {
                Console.WriteLine("  Finally Block: File stream was not opened (or was null).");
            }
        }
        Console.WriteLine("ProcessFile: Finished execution of method.");
    }

    // --- Example 4: Catching Exception variable and rethrowing ---
    static void PerformRiskyOperation(int value)
    {
        try
        {
            if (value < 0)
            {
                Console.WriteLine("  PerformRiskyOperation: Throwing ArgumentOutOfRangeException.");
                throw new ArgumentOutOfRangeException(nameof(value), "Value cannot be negative.");
            }
            Console.WriteLine("  PerformRiskyOperation: Operation successful.");
        }
        catch (ArgumentOutOfRangeException ex) // Catching the specific exception
        {
            Console.WriteLine($"  PerformRiskyOperation: Caught exception: {ex.Message}");
            Console.WriteLine($"  PerformRiskyOperation: Stack Trace:\n{ex.StackTrace}");
            Console.WriteLine("  PerformRiskyOperation: Re-throwing the original exception for higher-level handling.");
            throw; // Re-throws the original exception, preserving stack trace
        }
        catch (Exception ex) // General catch for unexpected issues
        {
            Console.WriteLine($"  PerformRiskyOperation: Caught a general exception: {ex.Message}");
            Console.WriteLine("  PerformRiskyOperation: Re-throwing a new exception type.");
            throw new ApplicationException("An unexpected error occurred during risky operation.", ex); // Wrap and rethrow
        }
    }


    public static void Main(string[] args)
    {
        Console.WriteLine("--- Starting Exception Handling Demo ---");

        // --- Demo 1: Basic Division by Zero ---
        Console.WriteLine("\n--- Demo 1: Basic Division by Zero ---");
        double num1 = 100, num2 = 0;
        double result;
        try
        {
            result = SafeDivision(num1, num2);
            Console.WriteLine($"{num1} divided by {num2} = {result}"); // This won't print
        }
        catch (DivideByZeroException) // No variable needed if you just want to acknowledge
        {
            Console.WriteLine("Main: Caught DivideByZeroException. Attempted divide by zero operation.");
        }
        Console.WriteLine("Main: Finished Demo 1.");

        // --- Demo 2: Exception Propagation ---
        Console.WriteLine("\n--- Demo 2: Exception Propagation ---");
        MethodA(); // Will call B, then C, catch in A
        Console.WriteLine("Main: Finished Demo 2. (Note: MethodA handled the exception)");

        Console.WriteLine("\n--- Demo 3: Using finally for Resource Cleanup ---");
        // Scenario 1: No error (file opens and closes)
        ProcessFile("testfile1.txt", false);

        // Scenario 2: Error occurs (file stream still closes in finally)
        ProcessFile("testfile2.txt", true); // This will throw an IOException

        // Note: You can demonstrate a FileNotFoundException by trying to open a non-existent file
        // and then commenting out the FileMode.OpenOrCreate in ProcessFile
        // For instance, change `FileMode.OpenOrCreate` to `FileMode.Open` in `ProcessFile`
        // and delete `testfile3.txt` before running:
        // ProcessFile("nonexistent_file.txt", false); // This would demonstrate FileNotFoundException


        Console.WriteLine("\n--- Demo 4: Catching and Rethrowing Exceptions ---");
        try
        {
            Console.WriteLine("Calling PerformRiskyOperation with a positive value:");
            PerformRiskyOperation(5); // No exception
            Console.WriteLine("Successfully finished positive operation.");

            Console.WriteLine("\nCalling PerformRiskyOperation with a negative value:");
            PerformRiskyOperation(-10); // Will throw and rethrow ArgumentOutOfRangeException
            Console.WriteLine("Successfully finished negative operation."); // This line won't be reached
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Main: Caught the re-thrown ArgumentOutOfRangeException: {ex.Message}");
            Console.WriteLine($"Main: Stack trace from re-thrown exception:\n{ex.StackTrace}");
        }
        catch (ApplicationException ex)
        {
            Console.WriteLine($"Main: Caught the re-thrown ApplicationException: {ex.Message}");
            Console.WriteLine($"Main: Inner exception: {ex.InnerException?.Message}"); // Access inner exception
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Main: Caught an unexpected exception: {ex.GetType().Name} - {ex.Message}");
        }


        Console.WriteLine("\n--- Exception Handling Demo Finished ---");
    }
}