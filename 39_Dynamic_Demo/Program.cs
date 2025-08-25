namespace _39_Dynamic_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var message  = "Hello, c#";
            Console.WriteLine(message);

            //message = 123;

            dynamic message2 = "hello, .Net";
            Console.WriteLine(message2);

            message2 = 123;


            int i = 'c';
            int j = (int)1.2324; 

            Console.WriteLine(j);
        }
    }
}
