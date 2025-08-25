using System.Collections;

namespace _34_collectionsDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] name = new string[10];   // Strongly type, fixed
            ArrayList name2 = new ArrayList(); // lossely type, dynamic //Low performance

            List<string> name3 = new List<string>();
            name3.Add("a");


            //2. Dictionary
            Dictionary<string, string> phoneBook = new Dictionary<string, string>();

            // Add entries to the phone book
            phoneBook.Add("John Doe", "123-456-7890");
            phoneBook.Add("Jane Smith", "987-654-3210");
            phoneBook.Add("Alice Wonderland", "555-123-4567");

            // Try adding a duplicate key (will throw an exception)
            phoneBook.Add("John Doee", "111-222-3333"); // This would cause a runtime error

            //3. HashSet
            //

            // Create a HashSet to store unique student names
            HashSet<string> studentRoster = new HashSet<string>();

            // Add names to the roster
            studentRoster.Add("Alice");
            studentRoster.Add("Bob");
            studentRoster.Add("Charlie");
            studentRoster.Add("Alice"); // This will be ignored because "Alice" already exists

            //4.queue

            // Create a Queue to simulate a line of customers
            Queue<string> customerQueue = new Queue<string>();

            // Enqueue (add to the back of the queue)
            customerQueue.Enqueue("Customer 1");
            customerQueue.Enqueue("Customer 2");
            customerQueue.Enqueue("Customer 3");

            string servedCustomer = customerQueue.Dequeue();
            Console.WriteLine($"Served: {servedCustomer}");

            //5. Stack.



        }
    }
}
