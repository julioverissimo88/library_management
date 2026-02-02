using FluentAssertions;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Infrasctructure.Context;
using LibraryManagement.Infrasctructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace LibraryManagement.Tests.Data
{
    public class BookRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly BookRepository _repository;
        private readonly SqliteConnection _connection;

        public BookRepositoryTests()
        {
            var loggerMock = new Mock<ILogger<BookRepository>>();
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new ApplicationDbContext(options);
            _context.Database.EnsureCreated();
            _repository = new BookRepository(_context, loggerMock.Object);
        }

        [Fact]
        public async Task AddAsync_ShouldPersistBookInDatabase()
        {
            var book = new Book("The Pragmatic Programmer", "Andrew Hunt", 1999, 3);
            await _repository.AddAsync(book);
            var bookInDb = await _context.Books.FindAsync(book.Id);
            bookInDb.Should().NotBeNull();
            bookInDb!.Title.Should().Be("The Pragmatic Programmer");
        }

        [Fact]
        public async Task GetByIdAsync_WhenBookExists_ShouldReturnBook()
        {
            var book = new Book("Domain-Driven Design", "Eric Evans", 2003, 1);
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();

            var result = await _repository.GetByIdAsync(book.Id);

            result.Should().NotBeNull();
            result!.Author.Should().Be("Eric Evans");
        }
        public void Dispose()
        {
            _connection.Close();
            _context.Dispose();
        }
    }
}
