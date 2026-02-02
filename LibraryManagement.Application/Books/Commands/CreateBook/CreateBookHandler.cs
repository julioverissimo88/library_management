using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Events;
using LibraryManagement.Domain.Interfaces.Repositories;
using MassTransit;
using MediatR;

namespace LibraryManagement.Application.Books.Commands.CreateBook
{
    public class CreateBookHandler : IRequestHandler<CreateBookCommand, Guid>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateBookHandler(IBookRepository bookRepository, IPublishEndpoint publishEndpoint)
        {
            _bookRepository = bookRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<Guid> Handle(CreateBookCommand request, CancellationToken cancellationToken)
        {
            var book = new Book(
                request.Title,
                request.Author,
                request.PublicationYear,
                request.Quantity);

            await _bookRepository.AddAsync(book);

            await _publishEndpoint.Publish(new BookCreatedEvent(
                book.Id, book.Title, book.Author, book.PublicationYear, book.AvailableQuantity
            ), cancellationToken);

            return book.Id;
        }
    }
}
