namespace _23_C_PassByReference_Ref
{
    internal class Program
    {
        public static void Main()
        {
            int count = 5;
            Console.WriteLine($"Before ref method: {count}"); // Output: 5
            IncrementByRef(ref count);
            Console.WriteLine($"After ref method: {count}");  // Output: 15 (changed!)
        }
        static void IncrementByRef(ref int c)
        {
            c = c + 10; // Changes the ORIGINAL 'count' variable
            Console.WriteLine($"Inside ref method: {c}"); // Output: 15
        }
    }
}
