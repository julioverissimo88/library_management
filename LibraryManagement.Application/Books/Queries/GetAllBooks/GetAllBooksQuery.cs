using LibraryManagement.Domain.Entities;
using MediatR;

namespace LibraryManagement.Application.Books.Queries.GetAllBooks
{
    public record GetAllBooksQuery() : IRequest<IEnumerable<Book>>;
}
