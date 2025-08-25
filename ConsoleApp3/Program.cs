namespace ConsoleApp3
{

    class NameCollection
    {
        private string[] names = new string[5];

        // The indexer.
        public string this[int index]
        {
            //get, to retriev a name from array
            get { 
                
                //validation logc
                if(index >= 0 && index < names.Length)
                {
                    return names[index];
                }
                throw new IndexOutOfRangeException("Index is out of bounds.");
            
            }

            //set the name to the array
            set {
                
                if(index >= 0 && index < names.Length)
                {
                    names[index] = value;
                }
                else
                {
                    throw new IndexOutOfRangeException("Index is out of bounds."));
                }
            
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Created a instance of class
            NameCollection nameList = new NameCollection();

            //2. Use the indexers 'set' accessor to add names to collection

            nameList[0] = "A";
            nameList[1] = "B";
            nameList[2] = "C";

            //3. use the get accessor to retrieve

            Console.WriteLine(nameList[1]);

            nameList[2] = "D";

            Console.WriteLine(nameList[2]);


        }
    }
}
