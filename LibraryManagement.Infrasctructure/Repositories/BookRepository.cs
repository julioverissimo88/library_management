using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrasctructure.Context;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Infrasctructure.Repositories
{
    public class BookRepository : BaseRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext context, ILogger<BookRepository> logger)
            : base(context, logger)
        {
        }
    }
}
