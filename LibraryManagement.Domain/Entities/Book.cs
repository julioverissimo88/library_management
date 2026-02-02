namespace LibraryManagement.Domain.Entities
{
    public class Book
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int PublicationYear { get; private set; }
        public int AvailableQuantity { get; private set; }
        private Book() { }

        public Book(string title, string author, int publicationYear, int initialQuantity, Guid? id = null)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("The book title is required.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("The book author is required.");

            if (initialQuantity < 0)
                throw new ArgumentException("Initial quantity cannot be negative.");

            Id = id ?? Guid.NewGuid();
            Title = title;
            Author = author;
            PublicationYear = publicationYear;
            AvailableQuantity = initialQuantity;
        }

        public void Borrow()
        {
            if (AvailableQuantity <= 0)
                throw new ArgumentException($"The book '{Title}' is not available for loan.");

            AvailableQuantity--;
        }

        public void Return()
        {
            AvailableQuantity++;
        }
    }
}
