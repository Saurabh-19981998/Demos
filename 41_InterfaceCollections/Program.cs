namespace _41_InterfaceCollections
{
    
    internal class Program
    {
        public void ProcessData(IDictionary<int, int> numbers)
        {
            //int[] numbers = new int[10] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 0 };
            //Can iterate
            foreach(var num in numbers)
            {
                Console.WriteLine(num);
            }

            numbers.Add(10, 10);
            numbers.Count();
            //numbers.Insert(0, 20);
        
        }


        static void Main(string[] args)
        {
           List<int> numbers = new List<int> { 1,2,3,4,5,6,7,8,9,0};
           Program p = new Program();
           p.ProcessData(numbers);
        }
    }
}
