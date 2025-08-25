namespace _28_DelegatePredicateType
{
    internal class Program
    {
        // ... (previous methods and Main content) ...

        static bool IsPositive(int number) => number > 0;
        static bool HasLengthGreaterThanFive(string text) => text.Length > 5;

        static void Main(string[] args)
        {
            // ... (previous Action/Func delegate demos) ...

            Console.WriteLine("\n--- Strongly Typed Delegates: Predicate ---");

            // Predicate<T>: Takes one parameter of type T, returns bool
            Predicate<int> isPositivePredicate = IsPositive;
            Console.WriteLine($"Is 10 positive? {isPositivePredicate(10)}");
            Console.WriteLine($"Is -5 positive? {isPositivePredicate(-5)}");

            // Lambda:
            Predicate<string> startsWithA = (s) => s.StartsWith("A");
            Console.WriteLine($"Does 'Apple' start with 'A'? {startsWithA("Apple")}");
            Console.WriteLine($"Does 'Banana' start with 'A'? {startsWithA("Banana")}");

            Console.WriteLine("\nPredicate delegate used for single-argument boolean tests.");
        }
        // ... (remaining Main content to follow) ...
    }
}
