using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace LibraryManagement.Infrasctructure.Repositories
{
    public class BookReadRepository : IBookReadRepository
    {
        private readonly IMongoCollection<Book> _books;
        private readonly ILogger<BookReadRepository> _logger;


        public BookReadRepository(IMongoClient mongoClient, IConfiguration configuration, ILogger<BookReadRepository> logger)
        {
            var database = mongoClient.GetDatabase(configuration["ConnectionStrings:MongoDatabaseName"]);
            _books = database.GetCollection<Book>("books");
            _logger = logger;
        }

        public async Task<Book?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Exec Repository [GetByIdAsync] with ID: {Id}", id);
            return await _books.Find(b => b.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Book>> GetAllAsync() =>
            await _books.Find(_ => true).ToListAsync();

        public async Task UpsertAsync(Book book)
        {
            _logger.LogInformation("Exec Repository [UpsertAsync] with Title: {Title}", book.Title);
            await _books.ReplaceOneAsync(
                filter: b => b.Id == book.Id,
                replacement: book,
                options: new ReplaceOptions { IsUpsert = true });
        }

    }
}
