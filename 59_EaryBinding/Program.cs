namespace _59_EaryBinding
{
    public class Person
    { 
        public string Name { get; set; }

        public void SayHello()
        {
            Console.WriteLine($"Hello my name is {Name}");
        }
    
    }
    
    internal class Program
    {
        static void Main(string[] args)
        {
            //early binding

            Person p = new Person();
            p.Name = "Alice";
            p.SayHello();


            object obj = new Person { Name = "Bob" };

            dynamic d = obj;

            d.SayHello();  //frontend or any other microservice
        }
    }
}
