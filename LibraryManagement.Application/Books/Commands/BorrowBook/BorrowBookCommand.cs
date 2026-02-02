using MediatR;

namespace LibraryManagement.Application.Books.Commands.BorrowBook
{    public record BorrowBookCommand(Guid BookId) : IRequest<Guid>;
}
