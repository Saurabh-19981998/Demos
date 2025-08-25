using System;

class Program
{
    // Method using 'ref'
    static void AddTenWithRef(ref int number)
    {
        // 'number' is already initialized and can be read.
        Console.WriteLine($"Inside AddTenWithRef: Initial value is {number}");
        number += 10;
        Console.WriteLine($"Inside AddTenWithRef: New value is {number}");
    }

    // Method using 'out'
    static void GetNumberWithOut(out int number)
    {
        // 'number' is not guaranteed to be initialized, so we must assign a value.
        // It's a compile-time error to try to read from it before assigning.
        number = 100;
        Console.WriteLine($"Inside GetNumberWithOut: Assigned value is {number}");
    }

    static void Main(string[] args)
    {
        // --- REF Example ---
        Console.WriteLine("--- REF Example ---");
        int myRefValue = 5; // Must be initialized
        Console.WriteLine($"Before ref method call: myRefValue = {myRefValue}");
        AddTenWithRef(ref myRefValue);
        Console.WriteLine($"After ref method call: myRefValue = {myRefValue}"); // Output: 15

        Console.WriteLine("\n");

        // --- OUT Example ---
        Console.WriteLine("--- OUT Example ---");
        int myOutValue; // Can be uninitialized
        // The following line would be a compile-time error:
        // Console.WriteLine(myOutValue);
        Console.WriteLine("Before out method call: myOutValue is unassigned");
        GetNumberWithOut(out myOutValue);
        Console.WriteLine($"After out method call: myOutValue = {myOutValue}"); // Output: 100
    }
}