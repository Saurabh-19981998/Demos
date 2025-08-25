namespace _2_GenericsDemo
{
    public class Pair<T1,T2>
    {
        public T1 First { get; set; }
        public T2 Second { get; set; }

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }
        public void DisplayPair()
        {
            Console.WriteLine($"First: {First}, Second: {Second}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Pair<int, string> newpair = new Pair<int , string>(10, "Hello");
            newpair.DisplayPair();

            Pair<string, double> newpair2 = new Pair<string, double>("Hi", 3.14);
            newpair2.DisplayPair();
        }
    }
}
