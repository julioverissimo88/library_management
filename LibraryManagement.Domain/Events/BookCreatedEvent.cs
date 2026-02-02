namespace LibraryManagement.Domain.Events
{
    public record BookCreatedEvent
    {
        public BookCreatedEvent(Guid id, string title, string author, int publicationYear, int quantity)
        {
            Id = id;
            Title = title;
            Author = author;
            PublicationYear = publicationYear;
            Quantity = quantity;
        }

        protected BookCreatedEvent() { }

        public Guid Id { get; init; }
        public string Title { get; init; }
        public string Author { get; init; }
        public int PublicationYear { get; init; }
        public int Quantity { get; init; }
    }
}
