namespace _27_DelegateFuncType
{
    internal class Program
    {
        // ... (previous methods and Main content) ...

        static int AddNumbers(int a, int b) => a + b;
        static bool IsEven(int number) => number % 2 == 0;
        static string GetGreeting(string name) => $"Hello, {name}!";
        static double CalculateArea(double radius) => Math.PI * radius * radius;
        static int GetRandomNumber() => new Random().Next(1, 100);

        static void Main(string[] args)
        {
            // ... (previous Action delegate demo) ...

            Console.WriteLine("\n--- Strongly Typed Delegates: Func ---");

            // Func<TResult>: Takes no parameters, returns TResult
            Func<int> randomNumberFunc = GetRandomNumber;
            Console.WriteLine($"Random number: {randomNumberFunc()}");
            // Lambda:
            Func<string> getCurrentTime = () => DateTime.Now.ToLongTimeString();
            Console.WriteLine($"Current time: {getCurrentTime()}");

            // Func<T, TResult>: Takes one parameter of type T, returns TResult
            Func<string, string> greetFunc = GetGreeting;
            Console.WriteLine($"Greeting: {greetFunc("Students")}");
            // Lambda:
            Func<int, bool> isEvenLambda = (num) => num % 2 == 0;
            Console.WriteLine($"Is 7 even? {isEvenLambda(7)}");

            // Func<T1, T2, TResult>: Takes two parameters, returns TResult
            Func<int, int, int> addFunc = AddNumbers;
            Console.WriteLine($"Sum of 8 and 3: {addFunc(8, 3)}");
            // Lambda:
            Func<double, double, double> calculateHypotenuse = (sideA, sideB) => Math.Sqrt(sideA * sideA + sideB * sideB);
            Console.WriteLine($"Hypotenuse of 3, 4: {calculateHypotenuse(3, 4)}");

            Console.WriteLine("\nFunc delegates used for methods returning values with various parameter counts.");
        }
        // ... (remaining Main content to follow) ...
    }
}
