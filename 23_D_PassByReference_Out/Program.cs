namespace _23_D_PassByReference_Out
{
    internal class Program
    {
        public static void Main()
        {
            // int result; // No need to initialize
            CalculateResult(10, 5, out int result); // 'result' is declared directly in the call
            Console.WriteLine($"Calculated result: {result}"); // Output: 50
        }
        static void CalculateResult(int a, int b, out int product)
        {
            product = a * b; // Must assign to 'product' before returning
                             // Console.WriteLine(product); // Cannot use 'product' before assigning a value
        }
    }
}
