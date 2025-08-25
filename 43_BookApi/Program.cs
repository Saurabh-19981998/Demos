
using _43_BookApi.Data;
using _43_BookApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace _43_BookApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddDbContext<BookDbContext>(options =>
                    options.UseInMemoryDatabase("BookListDb"));


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();


            app.MapGet("/books", GetAllBooks);
            app.MapGet("/books/{id:int}", GetBookById);
            app.MapPost("/books", CreateBook);

            app.Run();

        }

        // --- Endpoint Handlers (internal static for testability) ---

        /// <summary>
        /// Retrieves all books from the database.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <returns>A list of books.</returns>
        public static async Task<Results<Ok<List<Book>>, NotFound>> GetAllBooks(BookDbContext context)
        {
            var books = await context.Books.ToListAsync();
            return TypedResults.Ok(books);
        }

        /// <summary>
        /// Retrieves a single book by its ID.
        /// </summary>
        /// <param name="id">The ID of the book.</param>
        /// <param name="context">The database context.</param>
        /// <returns>The book if found, otherwise NotFound.</returns>
        public static async Task<Results<Ok<Book>, NotFound>> GetBookById(int id, BookDbContext context)
        {
            var book = await context.Books.FindAsync(id);
            return book is null ? TypedResults.NotFound() : TypedResults.Ok(book);
        }

        /// <summary>
        /// Creates a new book in the database.
        /// </summary>
        /// <param name="book">The book object to create.</param>
        /// <param name="context">The database context.</param>
        /// <returns>The created book with a 201 Created status, or BadRequest if validation fails.</returns>
        public static async Task<Results<CreatedAtRoute<Book>, BadRequest<string>>> CreateBook(Book book, BookDbContext context)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            {
                return TypedResults.BadRequest("Title and Author cannot be empty.");
            }
            if (book.PublicationYear <= 1500 || book.PublicationYear > DateTime.Now.Year)
            {
                return TypedResults.BadRequest("Invalid Publication Year.");
            }

            context.Books.Add(book);
            await context.SaveChangesAsync();
            // Return 201 Created with a Location header pointing to the new resource
            return TypedResults.CreatedAtRoute(book, "CreateBook", new { });
        }
    }

    
}
