namespace _35_InerfacesCollection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Interface Examples ---");

            List<string> myList = new List<string> { "Apple", "Banana", "Cherry" };

            // 1. As IEnumerable<T>
            Console.WriteLine("\nUsing as IEnumerable<string> (read-only iteration):");
            IEnumerable<string> enumerableList = myList;
            foreach (string fruit in enumerableList)
            {
                Console.WriteLine($"- {fruit}");
            }
            // enumerableList.Add("Grape"); // Compile-time error! IEnumerable doesn't have Add

            // 2. As ICollection<T>
            Console.WriteLine("\nUsing as ICollection<string> (add/remove/count):");
            ICollection<string> collectionList = myList;
            collectionList.Add("Date");
            Console.WriteLine($"Count: {collectionList.Count}");
            Console.WriteLine($"Contains 'Banana': {collectionList.Contains("Banana")}");
            collectionList.Remove("Apple"); // This works
            // collectionList[0]; // Compile-time error! ICollection doesn't have indexed access

            // 3. As IList<T>
            Console.WriteLine("\nUsing as IList<string> (indexed access, insert, remove at index):");
            IList<string> iList = myList; // myList now has Banana, Cherry, Date (after previous operations)
            Console.WriteLine($"Item at index 0: {iList[0]}"); // Output: Banana
            iList.Insert(1, "Fig"); // Insert "Fig" at index 1
            Console.WriteLine($"Item at index 1 after insert: {iList[1]}"); // Output: Fig

            Console.WriteLine("Final list content:");
            foreach (string fruit in iList)
            {
                Console.WriteLine($"- {fruit}");
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
