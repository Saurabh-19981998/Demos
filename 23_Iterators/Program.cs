namespace _23_Iterators
{
    internal class Program
    {
        class calculate
        {

            public IEnumerable<int> GetSetsOfNumbers()
            {
                int index = 0;
                while (index < 10) // First set of numbers
                    yield return index++;

                yield return 50; // A single, distinct number

                index = 100;
                while (index < 110) // Second set of numbers
                    yield return index++;
            }
        }

        static void Main(string[] args)
        {
            calculate c = new calculate();
            c.GetSetsOfNumbers();
        }
    }
}
