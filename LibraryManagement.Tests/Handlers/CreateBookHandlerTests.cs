using FluentAssertions;
using LibraryManagement.Application.Books.Commands.CreateBook;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Events;
using LibraryManagement.Domain.Interfaces.Repositories;
using MassTransit;
using Moq;

namespace LibraryManagement.Tests.Handlers
{
    public class CreateBookHandlerTests
    {
        private readonly Mock<IBookRepository> _bookRepositoryMock;
        private readonly Mock<IPublishEndpoint> _publishEndpointMock;
        private readonly CreateBookHandler _handler;

        public CreateBookHandlerTests()
        {
            _publishEndpointMock = new Mock<IPublishEndpoint>();
            _bookRepositoryMock = new Mock<IBookRepository>();
            _handler = new CreateBookHandler(_bookRepositoryMock.Object, _publishEndpointMock.Object);
        }

        [Fact]
        public async Task Handle_ValidCommand_ShouldCreateBookAndReturnId()
        {
            var command = new CreateBookCommand("Clean Code", "Robert Martin", 2008, 10);
            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            _bookRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Book>()), Times.Once);

            _publishEndpointMock.Verify(x => x.Publish(
                It.Is<BookCreatedEvent>(e => e.Title == command.Title && e.Id == result),
                It.IsAny<CancellationToken>()),
                Times.Once);

        }
    }
}
