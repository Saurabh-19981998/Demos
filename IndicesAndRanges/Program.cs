using System.Diagnostics.Tracing;

namespace IndicesAndRanges
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //length = 5 
            string[] words = [
               "First",//0      index from end ^5              
                "Second",//1                     ^4
                "Third",//2                      ^3
                "fourth",//3                     ^2
                "Fifth"//4                       ^1
               ];//words legth = 5               //^0 words.Length

            var new1 = words[1];
            var new2 = words[^1];


            string[] secondthirdfourth = words[1..4]; // contains "second", "third" and "fourth"

            foreach (var word in secondthirdfourth)
                Console.Write($"< {word} >");
            Console.WriteLine();

        }
    }
}
