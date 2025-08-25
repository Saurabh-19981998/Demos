namespace DI_Demo
{

    public class Vehicle
    {
        public void StartMakingVehicle()
        {
            Console.WriteLine("Starting make of vehicle with v6 engine");
            Engine engine = new Engine();
            engine.EngineHeatV2();
        }

    }

    public class Engine
    { 
     public void EngineHeatV2()
        {
            Console.WriteLine("Heat the engine");
        }

        public void EngineHeatV2(string En)
        {
            Console.WriteLine("Heat the engine");
        }

    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Vehicle veh = new Vehicle();
            veh.StartMakingVehicle();
        }
    }
}
