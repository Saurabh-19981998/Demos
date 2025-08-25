using System.Diagnostics;

namespace Tuples
{
    public class MathOperations
    { 
        public (int sum, int product) calculate(int a, int b)
        {
            int sum = a + b;
            int product = a * b;
            return (sum, product);
        }
    
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            MathOperations math = new MathOperations();
            var (sum, totalProduct) = math.calculate(5, 3);

            var Total = math.calculate(5, 10);
            Console.WriteLine(Total.Item1);
        }
    }
}
