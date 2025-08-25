using System.Collections;

namespace records
{
    public interface IDashboard
    {
        //public int MyProperty;
        public void Start_Engine()
        {
        }

    }

    public interface IEngine
    {
        //public int MyProperty;
        public void Start_Engine()
        {
        }

    }

    public abstract class AbstractDasboard
    {
        //public int MyProperty;
        public abstract void Start_Display_Abstract();

    }

    class TransportVehiclesAbstract : AbstractDasboard
    {
        public override void Start_Display_Abstract() { }
        
    }

    class TransportVehicles : IDashboard, IEngine
    {
        public void Start_Display()
        {
            Console.WriteLine("Transport vehicles display started");
        }

        public void Start_Display2()
        {
            Console.WriteLine("Transport vehicles display started");
        }
    }

    class SportsVehicles : IDashboard
    {
        public void Start_Display()
        {
            Console.WriteLine("Sporys vehicles display started");
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int[] i = new int[] { 1, 2, 3, 4, 5}; //Dynamic - no , Strongly type - yes

            ArrayList list1 = new ArrayList() { 1, "", true};
            list1.Add("Jagdish");//Dynamic - yes , Strongly type - no

            List<int> list = new List<int>();///Dynamic - yes , Strongly type - Yes


            Console.WriteLine("Hello, World!");
        }
    }
}
