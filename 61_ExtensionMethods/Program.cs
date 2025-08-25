using System.Globalization;

namespace _61_ExtensionMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string myString = "hello world";

             string b = myString.ToTitleCase();
            Console.WriteLine(b);
        }
    }
}
