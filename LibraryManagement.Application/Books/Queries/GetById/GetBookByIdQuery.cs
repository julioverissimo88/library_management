using LibraryManagement.Domain.Entities;
using MediatR;

namespace LibraryManagement.Application.Books.Queries.GetById
{
    public record GetBookByIdQuery(Guid Id) : IRequest<Book?>;
}
