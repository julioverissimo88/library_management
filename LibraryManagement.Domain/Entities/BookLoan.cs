namespace LibraryManagement.Domain.Entities
{
    public class BookLoan
    {
        public Guid Id { get; private set; }
        public Guid BookId { get; private set; }
        public DateTime LoanDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }
        public LoanStatus Status { get; private set; }

        private BookLoan() { }

        public BookLoan(Guid bookId)
        {
            if (bookId == Guid.Empty)
                throw new ArgumentException("Invalid Book Id.");

            Id = Guid.NewGuid();
            BookId = bookId;
            LoanDate = DateTime.UtcNow;
            Status = LoanStatus.Active;
        }

        /// <summary>
        /// Realiza a devolução do livro e altera o status para Devolvido.
        /// </summary>
        public void MarkAsReturned()
        {
            // Regra: Não é possível devolver um livro já devolvido
            if (Status == LoanStatus.Returned)
                throw new ArgumentException("This loan is already closed and the book has been returned.");

            ReturnDate = DateTime.UtcNow;
            Status = LoanStatus.Returned;
        }
    }
}
