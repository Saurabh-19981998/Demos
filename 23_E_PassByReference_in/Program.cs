namespace _23_E_PassByReference_in
{
    internal class Program
    {
        public struct LargePoint { public double X, Y, Z; }

        public static void Main()
        {
            LargePoint p = new LargePoint { X = 1.0, Y = 2.0, Z = 3.0 };
            PrintPoint(in p); // Pass by reference, but read-only
            Console.WriteLine($"Original point X: {p.X}"); // Output: 1.0
        }
        static void PrintPoint(in LargePoint point)
        {
             //point.X = 5.0; // COMPILE ERROR: Cannot assign to 'point.X' because it is a read-only variable.
            Console.WriteLine($"Point coordinates: ({point.X}, {point.Y}, {point.Z})");
        }
    }
}
