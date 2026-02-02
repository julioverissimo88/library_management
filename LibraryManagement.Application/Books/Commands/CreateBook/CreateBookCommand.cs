using MediatR;

namespace LibraryManagement.Application.Books.Commands.CreateBook
{
    public record CreateBookCommand(
    string Title,
    string Author,
    int PublicationYear,
    int Quantity) : IRequest<Guid>;
}
