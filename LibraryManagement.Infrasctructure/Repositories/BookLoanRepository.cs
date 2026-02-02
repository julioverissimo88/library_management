using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using LibraryManagement.Infrasctructure.Context;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Infrasctructure.Repositories
{
    public class BookLoanRepository : BaseRepository<BookLoan>, IBookLoanRepository
    {
        public BookLoanRepository(ApplicationDbContext context, ILogger<BookLoanRepository> logger) : base(context, logger)
        {
        }
    }
}
