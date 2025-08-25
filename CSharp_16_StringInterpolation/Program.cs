using System.Diagnostics;

namespace CSharp_16_StringInterpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var date = new DateTime(1731, 11, 25);
            //Console.WriteLine($"On {date:dddd,MMMM dd, yyyyy} Something great has happend");

            //var xs = new int[] { 1, 2, 7, 9 };
            //var ys = new int[] { 7, 9, 12 };

            //Console.WriteLine($"Find the intersection of {{{string.Join(",",xs)}}} and {{{string.Join(",", ys)}}} sets." );


            var userName = "Jane";
            var withoutInterpolate = "C:\\Users\\userName\\Documents";
            var stringWithEscapes = $"C:\\Users\\{userName}\\Documents";
            var verbatimInterpolated = $@"C:\Users\{userName}\Documents";

            Console.WriteLine(withoutInterpolate);
            Console.WriteLine(stringWithEscapes);
            Console.WriteLine(verbatimInterpolated);
        }
    }
}
