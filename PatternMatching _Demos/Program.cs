namespace PatternMatching__Demos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int? maybe = 12;

            if(maybe is int number)
            {
                Console.WriteLine($"The nullable int 'maybe' has the value {number}");
            }

            var obj = "";
            if(obj != null)
            {
                Console.WriteLine("This is else");
            }
        }
    }
}
