using DnsClient.Internal;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Events;
using LibraryManagement.Domain.Interfaces.Repositories;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace LibraryManagement.Infrasctructure.Messaging
{
    public class BookCreatedConsumer : IConsumer<BookCreatedEvent>
    {
        private readonly IBookReadRepository _readRepository;
        private readonly ILogger<BookCreatedConsumer> _logger;

        public BookCreatedConsumer(IBookReadRepository readRepository, ILogger<BookCreatedConsumer> logger)
        {
            _readRepository = readRepository;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookCreatedEvent> context)
        {
            var msg = context.Message;
            _logger.LogInformation("Receive new event message: Title {Title}", msg.Title);

            var book = new Book(msg.Title, msg.Author, msg.PublicationYear, msg.Quantity, msg.Id);

            await _readRepository.UpsertAsync(book);
        }
    }
}
