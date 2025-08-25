using _43_BookApi.Data;
using _43_BookApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Microsoft.EntityFrameworkCore;
using _43_BookApi.Data;
using _43_BookApi.Models;
using Microsoft.AspNetCore.Http.HttpResults; // For Ok, NotFound, BadRequest, CreatedAtRoute
using static _43_BookApi.Program;
using _43_BookApi; // To access the static handler methods directly


namespace _44_UnitTestsMinimal
{
    public class BookUnitTests
    {
        // Helper method to create a clean, isolated in-memory DbContext for each test
        private BookDbContext CreateInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<BookDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()) // Unique DB name per test
                .Options;
            return new BookDbContext(options);
        }

        [Fact]
        public async Task GetBookById_ReturnsNotFound_IfBookDoesNotExist()
        {
            // Arrange
            await using var context = CreateInMemoryDbContext(); // Start with an empty, fresh DB

            // Act
            // Directly call the handler method, providing a non-existent ID
            var result = await GetBookById(999, context);

            // Assert
            // The handler returns Results<Ok<Book>, NotFound>. We expect the NotFound part.
            Assert.IsType<NotFound>(result);
        }

        [Fact]
        public async Task GetBookById_ReturnsBook_IfBookExists()
        {
            // Arrange
            await using var context = CreateInMemoryDbContext();
            var book = new Book { Id = 1, Title = "Unit Test Book", Author = "Test Author", PublicationYear = 2023 };
            context.Books.Add(book);
            await context.SaveChangesAsync(); // Save to the in-memory DB

            // Act
            var result = await GetBookById(1, context);

            // Assert
            // Expect an Ok result containing the Book
            Assert.IsType<Ok<Book>>(result);
            var okResult = Assert.IsType<Ok<Book>>(result); // Cast to the specific Ok<Book> type
            Assert.NotNull(okResult.Value); // Ensure the value inside Ok is not null
            Assert.Equal(1, okResult.Value.Id);
            Assert.Equal("Unit Test Book", okResult.Value.Title);
        }

        [Fact]
        public async Task CreateBook_ReturnsBadRequest_IfTitleIsEmpty()
        {
            // Arrange
            await using var context = CreateInMemoryDbContext();
            var invalidBook = new Book { Title = "", Author = "Invalid Author", PublicationYear = 2020 };

            // Act
            var result = await CreateBook(invalidBook, context);

            // Assert
            // Expect a BadRequest result with a specific error message
            Assert.IsType<BadRequest<string>>(result);
            var badRequestResult = Assert.IsType<BadRequest<string>>(result);
            Assert.Contains("Title and Author cannot be empty.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateBook_ReturnsCreatedAtRoute_AndAddsBookToDb()
        {
            // Arrange
            await using var context = CreateInMemoryDbContext();
            var newBook = new Book { Title = "New Unit Test Book", Author = "New Author", PublicationYear = 2024 };

            // Act
            var result = await CreateBook(newBook, context);

            // Assert
            // Expect a CreatedAtRoute result (HTTP 201)
            Assert.IsType<CreatedAtRoute<Book>>(result);
            var createdResult = Assert.IsType<CreatedAtRoute<Book>>(result);
            Assert.NotNull(createdResult.Value);
            Assert.True(createdResult.Value.Id > 0); // EF Core should have assigned an ID
            Assert.Equal("New Unit Test Book", createdResult.Value.Title);

            // Verify the book was actually added to the in-memory database
            var bookInDb = await context.Books.FindAsync(createdResult.Value.Id);
            Assert.NotNull(bookInDb);
            Assert.Equal("New Unit Test Book", bookInDb.Title);
        }
    }
}
