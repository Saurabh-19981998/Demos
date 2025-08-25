namespace _3_AnonymousTypes
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Pages { get; set; }
        public decimal Price { get; set; }

     }
    internal class Program
    {
        static void Main(string[] args)
        {
            //1. Created a list of books and Displaying it with foreach loop
            List<Book> books = new List<Book>
            {
                new Book { Title = "Lord of Rings", Author = "abc" , Pages = 1100, Price = 27.88m},
                 new Book { Title = "Harry potter", Author = "xyz" , Pages = 500, Price = 2.88m},
                  new Book { Title = "Poo the Panda", Author = "bnm" , Pages = 1200, Price = 278.88m}
            };

            foreach(var book in books)
            {
                Console.WriteLine($"Title : {book.Title}, Author : {book.Author}, Pages : {book.Pages} and Price : {book.Price}");
            }

            //2. Use an anonymous type to project only title and Author
            var bookSUmmaries = from b in books
                                select new { b.Title, b.Author };

            //3. I want create a anonymous type not from collection
            var myInfo = new { Name = "Alice", Age = 30, city = "Pune" };
            Console.WriteLine($"Name: {myInfo.Name}, Age: {myInfo.Age}, City: {myInfo.city}");

            //4, check the equaloty of anonymous types
            var obj1 = new { Id = 1, Value = "Test" };
            var obj2 = new { Id = 1, Value = "Test" };

            Console.WriteLine($"obj1.Equals(obj2) : {obj1.Equals(obj2)}");

        }
    }
}
