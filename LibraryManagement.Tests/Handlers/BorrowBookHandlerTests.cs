using LibraryManagement.Application.Books.Commands.BorrowBook;
using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using Moq;
using FluentAssertions;

namespace LibraryManagement.Tests.Handlers
{
    public class BorrowBookHandlerTests
    {
        private readonly Mock<IBookRepository> _bookRepoMock;
        private readonly Mock<IBookLoanRepository> _loanRepoMock;
        private readonly BorrowBookHandler _handler;

        public BorrowBookHandlerTests()
        {
            _bookRepoMock = new Mock<IBookRepository>();
            _loanRepoMock = new Mock<IBookLoanRepository>();
            _handler = new BorrowBookHandler(_bookRepoMock.Object, _loanRepoMock.Object);
        }

        [Fact]
        public async Task Handle_WhenStockIsAvailable_ShouldDecreaseQuantityAndCreateLoan()
        {
            var bookId = Guid.NewGuid();
            var book = new Book("Test Book", "Author", 2020, 5); // Estoque = 5

            _bookRepoMock.Setup(r => r.GetByIdAsync(bookId)).ReturnsAsync(book);
            var command = new BorrowBookCommand(bookId);

            var result = await _handler.Handle(command, CancellationToken.None);

            result.Should().NotBeEmpty();
            book.AvailableQuantity.Should().Be(4); // Validando que diminuiu o estoque
            _loanRepoMock.Verify(r => r.AddAsync(It.IsAny<BookLoan>()), Times.Once);
            _bookRepoMock.Verify(r => r.UpdateAsync(book), Times.Once);
        }

        [Fact]
        public async Task Handle_WhenStockIsZero_ShouldThrowDomainException()
        {
            var bookId = Guid.NewGuid();
            var book = new Book("Out of Stock", "Author", 2020, 0); // Estoque = 0

            _bookRepoMock.Setup(r => r.GetByIdAsync(bookId)).ReturnsAsync(book);
            var command = new BorrowBookCommand(bookId);

            await _handler.Invoking(h => h.Handle(command, CancellationToken.None))
                  .Should().ThrowAsync<ArgumentException>()
                  .WithMessage("*not available*");

            _loanRepoMock.Verify(r => r.AddAsync(It.IsAny<BookLoan>()), Times.Never);
        }
    }
}
