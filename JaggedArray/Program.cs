namespace JaggedArray
{
    internal class Program
    {
        public required string LastName { get; set; }
        static void Main(string[] args)
        {

            LastName = "Jagdish";


        string[][] departmentNames = new string[3][];




            departmentNames[0] = new string[] { "HR", "Sales" };
            departmentNames[1] = new string[] { "ENgineering", "Research", "Development" };
            departmentNames[2] = new string[] { "Marketing" };

            Console.WriteLine(departmentNames[1][1]);

            for (int i=0; i< departmentNames.Length;i++) 
            {
                for (int j=0; j< departmentNames[i].Length;j++) 
                {
                    Console.WriteLine(departmentNames[i][j]);
                }
                Console.WriteLine();
            }
        }
    }
}
