namespace tuples_demo
{
    
    internal class Program
    {
        
       
        public static (int id, string name, bool isStudent) GetUSerDetails()
        {
            return (101, "Alice", true);
        }
        static void Main(string[] args)
        {
           var user = GetUSerDetails();

            object myObj = "hello";
            string s = myObj as string;
            

            if(myObj is string)
                {
                Console.WriteLine("myObject is a string.");
            }
        }
    }
}
