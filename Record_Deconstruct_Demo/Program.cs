namespace Record_Deconstruct_Demo
{
    public record PersonRecord(string FirstName, string LastName, string city);
    internal class Program
    {
        static void Main(string[] args)
        {
            var person = new PersonRecord("Arvind", "P", "Pune");
            var (fname, lname, city) = person;

        }
    }
}
