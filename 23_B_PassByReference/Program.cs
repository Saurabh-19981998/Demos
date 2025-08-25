namespace _23_B_PassByReference
{
    internal class Program
    {
        public class MyData { public int Value; }

        public static void Main()
        {
            MyData data = new MyData { Value = 10 };
            Console.WriteLine($"Before method: {data.Value}"); // Output: 10
            ModifyReferenceType(data);
            Console.WriteLine($"After method: {data.Value}");  // Output: 20 (changed!)

            // Demonstrate reassigning the parameter itself
            MyData originalData = new MyData { Value = 50 };
            Console.WriteLine($"Original data before reassign: {originalData.Value}"); // Output: 50
            ReassignReferenceType(originalData);
            Console.WriteLine($"Original data after reassign: {originalData.Value}"); // Output: 50 (unchanged!)
        }

        static void ModifyReferenceType(MyData d)
        {
            d.Value = 20; // Changes the object that 'd' and 'data' both point to.
            Console.WriteLine($"Inside method (modified): {d.Value}"); // Output: 20
        }

        static void ReassignReferenceType(MyData d)
        {
            d = new MyData { Value = 99 }; // 'd' now points to a NEW object. Original 'originalData' is unaffected.
            Console.WriteLine($"Inside method (reassigned): {d.Value}"); // Output: 99
        }
    }
}
