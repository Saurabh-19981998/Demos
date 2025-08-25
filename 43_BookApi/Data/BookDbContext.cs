using _43_BookApi.Models;
using Microsoft.EntityFrameworkCore;

namespace _43_BookApi.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> option) : base(option)
        {
                
        }

        public DbSet<Book> Books {  get; set; }
    }
}
