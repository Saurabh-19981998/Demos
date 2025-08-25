namespace _57_A_MemoryLeak
{
    internal class Program
    {
        // private, static, List which has type of Byte , object > memoryLeakList
        private static List<byte[]> memoryLeakList = new List<byte[]>();



        static void Main(string[] args)
        {
            Console.WriteLine("Press 'A' to allocate memory, 'S' to take snapshot" +
                "E to Exit");

            while (true)
            {
               var key =  Console.ReadKey(true).KeyChar;
                if(key == 'A' || key == 'a')
                {
                    AllocateMemory();
                }
                else if(key == 'S' || key == 's')
                {
                    Console.WriteLine("Taking snapshot");
                }
                else if (key == 'E' || key == 'e')
                {
                    break;
                }
            }
        }
        static void AllocateMemory()
        {
            byte[] largeArray = new byte[1024 * 1024];
            memoryLeakList.Add(largeArray);
            Console.WriteLine($"Allocated 1 MB. Total allocated: {memoryLeakList.Count} MB.");

        }
    }
}
