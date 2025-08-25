using System.Collections;

namespace HashTableDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Hashtable h1 = new Hashtable();

            h1.Add("username", "admin");
            h1.Add("Id", 101);
            h1.Add("IsAuth", true);

            int IsAuth = (int)h1["IsAuth"];
        }
    }
}
