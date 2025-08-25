namespace _1_Interface_Demo
{
    interface IDrawable
    {
        public void Draw();

        //string Color { get; set; }

    }

    interface IDeleteShape
    { 
        public void Delete();
    
    }


    public class Circle : IDrawable, IDeleteShape
    {
        public void Draw()
        {
            Console.WriteLine("LEts start drawing the Circle");
        }

        public void Delete()
        {

        }
    }

    public class Rectangle : IDrawable
    {
        public void Draw()
        {
            Console.WriteLine("LEts start drawing the Rectangle");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
