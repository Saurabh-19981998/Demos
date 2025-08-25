namespace _23_A_PassByValue
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int score = 100;
            Console.WriteLine($"Before method: {score}"); // Output: 100
            IncrementScore(score);
            Console.WriteLine($"After method: {score}");  // Output: 100 (still!)
        }
        static void IncrementScore(int s)
        {
            s = s + 10; // Only changes the COPY 's'
            Console.WriteLine($"Inside method: {s}"); // Output: 110
        }
    }
}
