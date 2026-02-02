using LibraryManagement.Domain.Entities;
using LibraryManagement.Domain.Interfaces.Repositories;
using MediatR;

namespace LibraryManagement.Application.Books.Commands.BorrowBook
{
    public class BorrowBookHandler : IRequestHandler<BorrowBookCommand, Guid>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IBookLoanRepository _loanRepository;

        public BorrowBookHandler(IBookRepository bookRepository, IBookLoanRepository loanRepository)
        {
            _bookRepository = bookRepository;
            _loanRepository = loanRepository;
        }

        public async Task<Guid> Handle(BorrowBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.BookId);

            if (book == null) throw new Exception("Livro não encontrado");

            book.Borrow();

            var loan = new BookLoan(book.Id);

            await _loanRepository.AddAsync(loan);
            await _bookRepository.UpdateAsync(book);

            return loan.Id;
        }
    }
}
