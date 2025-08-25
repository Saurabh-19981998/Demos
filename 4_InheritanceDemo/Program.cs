namespace _4_InheritanceDemo
{
    class A { }
    sealed class B : A { }

    public interface IFlyClub
    {
        public void Flying();
    }

    public class Superman : IFlyClub
    {
        public void Flying()
        {
            Console.WriteLine("");
        }

    }

    public class Shape
    {
        public virtual void Draw()
        {
            Console.WriteLine("Drawing a generic shape");
        }
    }

    public class Circle : Shape
    { 
        public override void Draw()
        {
            Console.WriteLine("Drawing a circle");
        }
    }

    public abstract class Vehicle
    {
        public abstract void StartEngine();

    }

    public class Car : Vehicle 
    {
        public override void StartEngine()
        {
            Console.WriteLine("Vehicle engine start by pressing key");
        }
    }

    public class bike : Vehicle
    {
        public override void StartEngine()
        {
            Console.WriteLine("bike engine start by kicking");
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
